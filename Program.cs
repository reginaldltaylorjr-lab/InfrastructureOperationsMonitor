using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using InfraOpsMonitor.Hubs;
using InfraOpsMonitor.Data;
using InfraOpsMonitor.Models;
using InfraOpsMonitor.Services;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddSignalR();

// Configure application observability with Azure Monitor.
var applicationInsightsConnectionString =
    builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

if (!string.IsNullOrWhiteSpace(applicationInsightsConnectionString))
{
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource =>
            resource.AddService("InfraOpsMonitor"))
        .UseAzureMonitor(options =>
        {
            options.ConnectionString =
                applicationInsightsConnectionString;
        });
}

builder.Services.AddDbContext<InfraOpsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 6,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<InfraOpsDbContext>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "InfraOps Monitor API",
        Version = "v1",
        Description = "REST API endpoints for infrastructure monitoring, service health, server utilization, and incident response data."
    });
});

builder.Services.AddScoped<InfrastructureSimulationService>();

builder.Services.AddHealthChecks()
    .AddSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "Azure SQL Database");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InfraOpsDbContext>();
    db.Database.Migrate();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InfraOpsDbContext>();

    if (!context.Servers.Any())
    {
        var servers = new List<Server>
        {
            new Server
            {
                ServerName = "APP-SRV-01",
                IpAddress = "10.10.1.15",
                EnvironmentName = "Production",
                HealthStatus = "Healthy",
                CpuUsage = 42,
                MemoryUsage = 58
            },
            new Server
            {
                ServerName = "DB-SRV-01",
                IpAddress = "10.10.1.25",
                EnvironmentName = "Production",
                HealthStatus = "Warning",
                CpuUsage = 71,
                MemoryUsage = 82
            },
            new Server
            {
                ServerName = "API-SRV-02",
                IpAddress = "10.10.2.10",
                EnvironmentName = "QA",
                HealthStatus = "Critical",
                CpuUsage = 92,
                MemoryUsage = 88
            }
        };

        context.Servers.AddRange(servers);
        context.SaveChanges();

        context.Services.AddRange(
            new Service
            {
                ServiceName = "Authentication API",
                ServiceType = "API",
                Status = "Healthy",
                UptimePercentage = 99,
                LastChecked = DateTime.Now.AddMinutes(-2),
                ServerId = servers[0].Id
            },
            new Service
            {
                ServiceName = "Inventory Sync Service",
                ServiceType = "Background Worker",
                Status = "Warning",
                UptimePercentage = 96,
                LastChecked = DateTime.Now.AddMinutes(-7),
                ServerId = servers[1].Id
            },
            new Service
            {
                ServiceName = "Order Processing API",
                ServiceType = "API",
                Status = "Critical",
                UptimePercentage = 87,
                LastChecked = DateTime.Now.AddMinutes(-15),
                ServerId = servers[2].Id
            },
            new Service
            {
                ServiceName = "Reporting Dashboard",
                ServiceType = "Web App",
                Status = "Healthy",
                UptimePercentage = 98,
                LastChecked = DateTime.Now.AddMinutes(-4),
                ServerId = servers[0].Id
            }
        );

        context.Incidents.AddRange(
            new Incident
            {
                IncidentTitle = "Order Processing API timeout",
                Description = "API response times exceeded acceptable threshold in QA environment.",
                Severity = "Critical",
                Status = "Open",
                AssignedEngineer = "Reginald Taylor",
                CreatedAt = DateTime.Now.AddMinutes(-35)
            },
            new Incident
            {
                IncidentTitle = "Database memory utilization high",
                Description = "Production database server memory usage exceeded 80%.",
                Severity = "High",
                Status = "Acknowledged",
                AssignedEngineer = "Systems Team",
                CreatedAt = DateTime.Now.AddHours(-2)
            },
            new Incident
            {
                IncidentTitle = "Inventory sync delayed",
                Description = "Background sync service processing slower than expected.",
                Severity = "Medium",
                Status = "In Progress",
                AssignedEngineer = "Cloud Ops",
                CreatedAt = DateTime.Now.AddHours(-5)
            }
        );

        context.SaveChanges();
    }
}


using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<Program>>();

    string[] roles = { "Admin", "Viewer" };

    // Ensure application roles exist.
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create role: {role}");
            }
        }
    }

    // Seed accounts using environment-specific configuration.
    async Task SeedUserAsync(string role)
    {
        var email = app.Configuration[$"SeedUsers:{role}:Email"];
        var password = app.Configuration[$"SeedUsers:{role}:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Account seeding skipped for role {Role}. " +
                "Required configuration is missing.", role);

            return;
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult =
                await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                var errorCodes = string.Join(", ",
                    createResult.Errors.Select(error => error.Code));

                throw new InvalidOperationException(
                    $"Failed to create seeded user for role: {role}. " +
                    $"Identity error codes: {errorCodes}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult =
                await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to assign role: {role}");
            }
        }

        logger.LogInformation(
            "Account provisioning verified for role {Role}.", role);
    }

    if (app.Configuration.GetValue<bool>("SeedUsers:Enabled"))
    {
        await SeedUserAsync("Admin");
        await SeedUserAsync("Viewer");
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "InfraOps Monitor API v1");
});
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<MonitoringHub>("/monitoringHub");

app.MapRazorPages();

app.MapHealthChecks("/health");

    app.Run();
