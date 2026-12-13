# 🛒 ShopAction

A small **eCommerce learning project** built with **ASP.NET Core (.NET 11) Minimal APIs**, **Clean Architecture** and **PostgreSQL**.

## Overview

ShopAction started in 2020 as a personal playground to learn ASP.NET Core, Docker and modern .NET practices. It has recently been upgraded to **.NET 11** with **EF Core 11 (Npgsql/PostgreSQL)**.

The API currently implements the **Users module** — paged listing, detail, create, update, delete and change password — exposed as Minimal API endpoints with **Swagger UI** in Development. Database migrations are applied automatically at startup. Product catalog, shopping cart and checkout are the next milestones.

> ⚠️ Learning project under active development — not production-ready.

## Tech Stack

- **.NET 11** — ASP.NET Core Minimal APIs
- **EF Core 11 + Npgsql** — PostgreSQL, code-first migrations
- **Swashbuckle** — Swagger / OpenAPI
- **.NET Aspire AppHost** — orchestration (work in progress)
- **xUnit** — integration test project (scaffolding)
- **GitHub Actions** — build & publish CI on `develop`, `master`, `feature/**`

## Architecture

The solution follows **Clean Architecture** — dependencies always point inward, the Domain knows nothing about anyone:

- **ShopAction.Domain** — entities and repository/unit-of-work abstractions
- **ShopAction.Application** — feature-oriented services (e.g. `Features/Users`), specifications, common interfaces
- **ShopAction.Infrastructure** — `AppDbContext`, generic repositories, unit of work, EF Core migrations
- **ShopAction.Web** — Minimal API endpoints, Swagger, DI composition root
- **ShopAction.CrossCutting** — shared constants/extensions (scaffolding)
- **ShopAction.AppHost** — .NET Aspire orchestrator (empty shell for now)
- **ShopAction.IntegrationTest** — xUnit test project (scaffolding)

**Patterns:** Repository, Unit of Work, Specification, Dependency Injection — each layer registers itself via its own `AddApplication()` / `AddInfrastructure()` extensions.

## Getting Started

You need the **.NET 11 SDK** and a **PostgreSQL** instance. Point the `DefaultConnection` connection string at your database (defaults are in `appsettings.Development.json`), then run the `ShopAction.Web` project. Migrations run automatically; open `/swagger` to explore the API.

## Roadmap

- Product catalog, shopping cart & checkout
- JWT authentication
- Real integration tests
- Wire up the Aspire AppHost & modernize the legacy Dockerfile
- A frontend client

## License

No license yet — for learning purposes only.
