# InfraOps Monitor

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-Backend-239120)
![Docker](https://img.shields.io/badge/Docker-Containerized-2496ED)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927)
![Azure](https://img.shields.io/badge/Azure-Cloud-0078D4)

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

Originally developed using .NET 8 and deployed to Microsoft Azure, the application has been modernized to .NET 10 and validated within a multi-container Docker environment.

## System Architecture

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
git clone https://github.com/reginaldtaylorjr-lab/InfraOpsMonitor.git
cd InfraOpsMonitor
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

## Azure Cloud and CI/CD Experience

Earlier project iterations were deployed using:

- Microsoft Azure App Service
- Azure SQL Database
- GitHub Actions
- Automated application deployment workflows
- Entity Framework Core database migrations

Previous deployment workflow:

```mermaid
flowchart LR
    A[GitHub Push] --> B[GitHub Actions]
    B --> C[Application Build]
    C --> D[Azure App Service]
    D --> E[Azure SQL Database]
```

Cloud deployment troubleshooting included:

- Azure App Service startup failures
- HTTP 500.30 application startup errors
- Azure SQL firewall configuration
- Database connection string configuration
- Entity Framework migration sequencing
- Application diagnostics and log streaming

Historical Azure deployment experience is retained as part of the project.

The currently validated deployment is the local .NET 10 Docker Compose environment.

## Operational Validation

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

Production deployment would require additional controls, including:

- HTTPS and trusted certificates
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
- Azure monitoring integrations
- Automated container deployment pipelines

## Author

**Reginald Taylor**

Software Engineering | Systems Engineering | Cloud & DevOps

GitHub: https://github.com/reginaldtaylorjr-lab
