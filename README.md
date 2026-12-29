# InfraOps Monitor

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-Backend-239120)
![Docker](https://img.shields.io/badge/Docker-Containerized-2496ED)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927)
![Azure](https://img.shields.io/badge/Azure-Cloud-0078D4)

## Live Demo

| Resource | Link |
|---|---|
| Live application | [Open dashboard](https://infraopsmonitor-taylorr-project-ehapcmcub0audvgu.westcentralus-01.azurewebsites.net) |
| API documentation | [Swagger UI](https://infraopsmonitor-taylorr-project-ehapcmcub0audvgu.westcentralus-01.azurewebsites.net/swagger) |
| Health check | [Application health](https://infraopsmonitor-taylorr-project-ehapcmcub0audvgu.westcentralus-01.azurewebsites.net/health) |
| Dashboard summary API | [JSON metrics](https://infraopsmonitor-taylorr-project-ehapcmcub0audvgu.westcentralus-01.azurewebsites.net/api/dashboard/summary) |

For read-only dashboard access, use the dedicated Viewer account (`viewer@infraops.com`). Demo password available from the author upon request. Administrative credentials are not published.

The application uses simulated infrastructure data, not real production systems. The free-tier deployment may experience cold-start delays or temporary unavailability when resource quotas are exhausted.

## Engineering Highlights

- Modernized an ASP.NET Core application from .NET 8 to .NET 10 and deployed it to Azure App Service.
- Automated build and deployment with GitHub Actions using federated OpenID Connect (OIDC) authentication instead of publish-profile credentials.
- Implemented Azure SQL connection retries, application health checks, role-based access and operational audit logging.
- Validated four REST endpoints and the health endpoint with HTTP 200 responses; individual warm-state requests completed in under 500 ms.
- Validated Docker container recreation, persistent SQL data and authentication key persistence.

## Overview

InfraOps Monitor is a containerized infrastructure operations and monitoring platform designed to simulate enterprise systems engineering, DevOps, and IT operations workflows.

The application provides centralized infrastructure visibility, service health monitoring, incident management, real-time operational updates, administrative controls, and REST API integrations.

The project demonstrates practical experience in:

- Software engineering and backend development
- Infrastructure monitoring and systems integration
- Containerization and service orchestration
- Database management and persistence
- Authentication and role-based authorization
- Operational troubleshooting and resilience
- Cloud infrastructure and CI/CD automation

Originally developed using .NET 8, the application has been modernized to .NET 10 and validated both on Microsoft Azure and in a multi-container Docker environment.

## Azure Cloud Architecture

```mermaid
flowchart TD
    U[Browser] -->|HTTPS| A[Azure App Service - .NET 10]
    A --> B[Identity and RBAC]
    A --> C[REST API and Swagger]
    A --> D[SignalR]
    A --> E[Health checks]
    A --> F[(Azure SQL Database - Serverless)]
    E --> F
    G[GitHub Actions] -->|OIDC authenticated deployment| A
```

## Local System Architecture

```mermaid
flowchart TD
    U[Admin / Viewer Browser] -->|localhost:8080| A

    subgraph Docker Compose Environment
        A[ASP.NET Core MVC - .NET 10]
        A --> B[REST API / Swagger]
        A --> C[SignalR Monitoring]
        A --> D[Identity / RBAC]
        A -->|Internal TCP 1433| E[SQL Server 2022]
        E --> F[(Persistent SQL Data Volume)]
        D --> G[(Persistent Data Protection Keys)]
    end
```

The architecture separates application execution, database storage, authentication key persistence, and local configuration.

## Core Features

### Infrastructure Monitoring Dashboard

- Server health and environment monitoring
- CPU and memory utilization
- Service health distribution
- Incident severity analytics
- Searchable and filterable infrastructure views
- Dynamic charts and operational KPI cards
- Status-aware visual indicators
- Automatic refresh and last-updated timestamps

### Real-Time Monitoring

- SignalR client/server communication
- Live monitoring connection notifications
- Infrastructure metric refresh notifications
- Background infrastructure simulation service

The simulation engine dynamically updates infrastructure metrics and service health states to demonstrate operational monitoring behavior.

### REST API and OpenAPI Documentation

Infrastructure data is exposed through REST-style JSON endpoints:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/servers | Infrastructure server data |
| GET | /api/services | Service health information |
| GET | /api/incidents | Operational incident data |
| GET | /api/dashboard/summary | Dashboard summary metrics |
| GET | /health | Application health status |

Swagger/OpenAPI provides interactive API documentation and testing.

### Authentication and Authorization

- ASP.NET Core Identity
- Role-based access control (RBAC)
- Admin and Viewer roles
- Protected dashboard functionality
- Restricted administrative operations
- Environment-based account provisioning
- Identity provisioning error diagnostics

Viewer accounts are prevented from accessing administrative routes.

### Administrative Operations

Server management:

- Create infrastructure servers
- Edit server details
- Delete servers

Incident management:

- Create incidents
- Edit incidents
- Resolve incidents
- Delete incidents

### Audit Logging

Administrative operations are recorded with:

- Authenticated user
- Action performed
- Entity type
- Entity name
- Timestamp

Audit logging supports operational accountability and change tracking.

## Technology Stack

### Backend

- .NET 10
- ASP.NET Core MVC
- C#
- Entity Framework Core
- LINQ
- ASP.NET Core Identity
- SignalR
- REST APIs
- Swagger/OpenAPI

### Frontend

- Razor Views
- Bootstrap 5
- Chart.js
- JavaScript

### Database

- SQL Server 2022
- Azure SQL Database
- Entity Framework Core migrations
- Persistent Docker volumes

### Infrastructure and DevOps

- Docker
- Docker Compose
- Microsoft Azure App Service
- GitHub Actions
- CI/CD automation
- Git and GitHub
- Application and database health checks

## Docker Architecture

The local deployment consists of two independently managed containers.

| Component | Responsibility |
|-----------|----------------|
| infraopsmonitor-app | ASP.NET Core application |
| infraops-sqlserver | SQL Server 2022 database |

Infrastructure characteristics:

- Dedicated Docker bridge network
- SQL Server connectivity through internal container networking
- Application port restricted to localhost
- Database health-based startup dependency
- Non-root application execution
- Environment-based credential configuration
- Persistent database storage
- Persistent ASP.NET Core Data Protection keys
- Automatic container restart policy

## Local Deployment

### Prerequisites

- Docker Desktop with Linux container support
- Docker Compose
- Git
- Sufficient memory for SQL Server and the application

### 1. Clone the Repository

```bash
git clone https://github.com/reginaldtaylorjr-lab/InfrastructureOperationsMonitor.git
cd InfrastructureOperationsMonitor
```

### 2. Configure Environment Variables

Copy the environment template.

PowerShell:

```powershell
Copy-Item .env.example .env
```

Populate the following variables in the local .env file:

- SQL_SA_PASSWORD
- SEED_ADMIN_EMAIL
- SEED_ADMIN_PASSWORD
- SEED_VIEWER_EMAIL
- SEED_VIEWER_PASSWORD

Passwords must satisfy SQL Server and ASP.NET Core Identity password requirements as applicable.

Never commit the populated .env file.

### 3. Build the Application Image

```bash
docker compose build infraopsmonitor
```

### 4. Initialize the Data Protection Volume

The application uses an external Docker volume to preserve authentication keys independently of the application container lifecycle.

```bash
docker volume create infraopsmonitor_dataprotection-keys
```

Initialize ownership and permissions for the non-root application user:

```bash
docker run --rm --user 0:0 --entrypoint /bin/sh -v infraopsmonitor_dataprotection-keys:/keys infraopsmonitor:net10 -c "chown 1654:1654 /keys && chmod 700 /keys"
```

### 5. Start the Environment

```bash
docker compose up -d
```

Verify container status:

```bash
docker compose ps
```

### 6. Access the Application

| Resource | URL |
|----------|-----|
| Dashboard | http://localhost:8080 |
| Admin Portal | http://localhost:8080/Admin |
| Swagger UI | http://localhost:8080/swagger |
| Health Check | http://localhost:8080/health |

Authenticate using the locally configured Admin or Viewer credentials.

### 7. Stop the Environment

```bash
docker compose down
```

The database and external Data Protection volumes remain available for subsequent deployments.

Avoid deleting persistent volumes unless intentionally resetting the environment.

## Data Persistence and Operational Resilience

The application uses separate persistent storage for:

- SQL Server database files
- ASP.NET Core Data Protection keys

Container recreation testing demonstrated that:

- Application containers can be replaced independently.
- SQL Server can remain operational during application recreation.
- Database records persist across container recreation.
- Administrative audit history remains available.
- Authentication keys retain matching SHA-256 checksums.
- Existing authenticated browser sessions survive application recreation.
- The application health endpoint returns HTTP 200 Healthy.

These tests demonstrate separation between application lifecycle and persistent operational state.

## Database Backup

A native SQL Server database backup was created before container recreation testing.

The backup was:

- Generated within the SQL Server environment
- Copied from the container to external host storage
- Verified for file existence and size
- Recorded using a SHA-256 checksum

Backup files are maintained outside the source repository.

A complete database restore exercise remains a future validation activity.

## Azure Cloud and CI/CD

The current cloud deployment uses Azure App Service (Windows, West Central US) and Azure SQL Database (Central US). GitHub Actions builds and deploys the application using OIDC federated authentication. Application configuration and account provisioning use environment-specific settings rather than committed credentials.

```mermaid
flowchart LR
    A[GitHub pull request] --> B[Build validation]
    B --> C[Merge to main]
    C --> D[GitHub Actions build and deploy]
    D -->|OIDC| E[Azure App Service]
    E --> F[(Azure SQL Database)]
```

Cloud troubleshooting included startup errors, SQL firewall and connection configuration, migration sequencing and application diagnostics. EF Core SQL connection resiliency is configured with up to six retries and a maximum retry delay of 30 seconds.

### Cloud Cost Optimization

- Free App Service plan and Azure SQL serverless free offer.
- SQL minimum capacity of 0.5 vCores, maximum of 2 vCores and a 60-minute idle auto-pause delay.
- Database configured to pause when the monthly free allowance is exhausted rather than incur SQL overage charges.
- Last reviewed Azure cost analysis reported $0.00 for the filtered portfolio resources; this is a historical observation, not a guarantee of future costs.

### Cloud Performance and Recovery Validation

| Endpoint | HTTP status | Observed warm response |
|---|---|---:|
| `/api/servers` | 200 | 314 ms |
| `/api/services` | 200 | 280 ms |
| `/api/incidents` | 200 | 303 ms |
| `/api/dashboard/summary` | 200 | 463 ms |
| `/health` | 200 | 489 ms |

A cold-start recovery test returned HTTP 200 Healthy in 57.47 seconds after the application was stopped and the database paused. Azure SQL was observed transitioning from Paused to Resuming to Online. These are individual measurements, not load-test averages or availability guarantees.

External validation also confirmed public repository access, Viewer login, dashboard rendering, SignalR connectivity, administrative access denial for Viewer, and Swagger availability. A dependency scan including transitive packages reported no known vulnerabilities from the configured sources at the time of testing.

## Local Operational Validation

| Validation | Result |
|------------|--------|
| Application container startup | Passed |
| SQL Server container health | Passed |
| Application health endpoint | Passed |
| Admin authentication | Passed |
| Viewer authentication | Passed |
| Viewer administrative access restriction | Passed |
| Server creation and modification | Passed |
| Incident resolution | Passed |
| REST API responses | Passed |
| Audit logging | Passed |
| Database persistence | Passed |
| Application container recreation | Passed |
| Data Protection key persistence | Passed |
| Authentication session persistence | Passed |
| Database backup creation | Passed |

## Security Considerations

The local environment implements:

- Role-based authorization
- Non-root application execution
- Localhost-only application port binding
- Internal database networking
- Environment-based credential configuration
- Restricted authentication key file permissions
- Git and Docker build exclusions for sensitive files

The Docker Compose environment is intended for local development and portfolio demonstration.

A production-grade deployment beyond this portfolio demonstration would require additional controls, including:

- HTTPS and trusted certificates for any additional deployment environments
- Managed secret storage
- Least-privilege database credentials
- Encryption of Data Protection keys at rest
- Production-specific account provisioning
- Production API security review
- Backup retention and tested recovery procedures

## Engineering Concepts Demonstrated

- Multi-container application architecture
- Infrastructure and service monitoring
- Distributed application communication
- REST API development and integration
- Database persistence and lifecycle management
- Authentication and authorization
- Operational incident management
- Auditability and accountability
- Application health monitoring
- Container lifecycle troubleshooting
- Cloud deployment and CI/CD automation

## Future Enhancements

- Automated integration testing
- Database restore validation
- Production-grade secret management
- Enhanced API security
- Advanced operational analytics
- Monitoring alert simulation
- Azure Monitor / Application Insights integration using OpenTelemetry (development preserved on a separate feature branch; not yet deployed or validated in the live application)
- Automated container deployment pipelines

## Author

**Reginald Taylor**

Software Engineering | Systems Engineering | Cloud & DevOps

GitHub: https://github.com/reginaldtaylorjr-lab
