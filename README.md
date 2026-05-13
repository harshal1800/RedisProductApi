# Redis Product API

ASP.NET Core Web API project using:

- ASP.NET Core 8
- SQL Server
- Entity Framework Core
- Redis Distributed Cache
- Docker

## Features

- Product CRUD APIs
- Redis distributed caching
- Cache hit / cache miss implementation
- Cache invalidation after CRUD operations
- SQL Server integration using EF Core
- Dockerized Redis setup

---

# Technologies Used

- ASP.NET Core Web API
- C#
- SQL Server
- EF Core
- Redis
- Docker

---

# Project Architecture

Client
↓
ASP.NET Core API
↓
Redis Cache
↓ (cache miss only)
SQL Server

---

# Required Software

Install:

- Visual Studio 2022
- SQL Server
- SSMS
- Docker Desktop
- .NET 8 SDK

---

# Run Redis Using Docker

Open terminal and run:

```bash
docker start redis-cache
```

If container does not exist:

```bash
docker run --name redis-cache -p 6379:6379 -d redis
```

Verify Redis:

```bash
docker ps
```

---

# Database Setup

Open Package Manager Console:

```powershell
Update-Database
```

This creates database tables using EF Core migrations.

---

# Run Project

Open project in Visual Studio.

Press:

```text
F5
```

Swagger UI will open automatically.

---

# Redis Cache Flow

GET Products:
- First request → CACHE MISS → SQL Server → Redis
- Next request → CACHE HIT → Redis

POST/PUT/DELETE:
- Updates database
- Removes Redis cache
- Next GET fetches fresh data

---

# Redis Package

```powershell
Install-Package Microsoft.Extensions.Caching.StackExchangeRedis -Version 8.0.8
```

---

# EF Core Packages

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.8

Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.8
```

---

# Interview Concepts Learned

- Distributed Caching
- Cache Aside Pattern
- Cache Invalidation
- Cache Hit & Cache Miss
- EF Core Migrations
- Dependency Injection
- Docker Containers
- Redis Integration

---

# Resume Points

- Implemented Redis distributed caching in ASP.NET Core Web API to improve API performance and reduce database load.

- Built Product CRUD APIs using ASP.NET Core, EF Core, SQL Server, and Redis.

- Implemented cache-aside pattern with cache invalidation strategy after CRUD operations.

- Containerized Redis locally using Docker.


//by harshal chavhan 