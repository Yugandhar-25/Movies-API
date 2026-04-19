# Movies API

A RESTful Web API for managing movie data, built with **.NET 10**, **ASP.NET Core Minimal APIs**, and **Entity Framework Core 10**. Follows Domain-Driven Design (DDD) principles with a clean, production-ready structure.

> Built by following the [codewithmukesh.com CRUD with EF Core guide](https://codewithmukesh.com/blog/aspnet-core-webapi-crud-with-entity-framework-core-full-course/).

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 10 (Minimal APIs) |
| ORM | Entity Framework Core 10 (Code First) |
| Database | PostgreSQL (via Docker) |
| API Docs | Scalar UI (OpenAPI) |
| Language | C# / .NET 10 |

---

## Features

- Full **CRUD** operations for Movies
- **Domain-Driven Design** — `EntityBase`, factory methods, private setters
- **DTOs** to decouple domain models from API contracts
- **Code First Migrations** with EF Core
- **Data Seeding** using `UseSeeding` / `UseAsyncSeeding`
- **Scalar UI** for interactive API documentation
- **IEntityTypeConfiguration** for clean entity mapping
- `AsNoTracking()` on read queries for better performance

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/movies` | Create a new movie |
| `GET` | `/api/movies` | Get all movies |
| `GET` | `/api/movies/{id}` | Get a movie by ID |
| `PUT` | `/api/movies/{id}` | Update a movie |
| `DELETE` | `/api/movies/{id}` | Delete a movie |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Visual Studio 2022/2026](https://visualstudio.microsoft.com/downloads/) or VS Code

### 1. Clone the repository

```bash
git clone https://github.com/Yugandhar-25/Movies-API.git
cd Movies-API
```

### 2. Start PostgreSQL with Docker

```bash
docker compose up -d
```

This spins up a PostgreSQL 17 instance on port `5432`.

### 3. Apply Migrations

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

Open your browser and navigate to `https://localhost:{port}/scalar/v1` to explore the API via Scalar UI.

---

## Project Structure

```
Movies-API/
├── Endpoints/          # Minimal API route definitions
├── Models/             # Domain entities (Movie, EntityBase)
├── DTOs/               # Request and response data transfer objects
├── Services/           # IMovieService + MovieService implementation
├── Persistence/
│   ├── MovieDbContext.cs
│   └── Configurations/  # IEntityTypeConfiguration classes
├── Migrations/          # EF Core code-first migrations
├── appsettings.json
├── docker-compose.yml
└── Program.cs
```

---

## Sample Request

**POST** `/api/movies`

```json
{
  "title": "Inception",
  "genre": "Sci-Fi",
  "releaseDate": "2010-07-16T00:00:00Z",
  "rating": 8.8
}
```

> Note: `releaseDate` must be in ISO 8601 format with timezone (e.g. `2010-07-16T00:00:00Z`)

---

## What I Learned

- Designing domain entities using DDD patterns (`EntityBase`, factory methods, validation)
- Setting up EF Core with PostgreSQL and Docker
- Using `IEntityTypeConfiguration` to keep entity config separate from domain models
- Building clean Minimal API endpoints using route groups
- Implementing DTOs to protect internal models from API consumers

---
