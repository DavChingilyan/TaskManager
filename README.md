# Task Manager API

A REST API for managing personal tasks, built with **ASP.NET Core 8**, **Entity Framework Core** and **JWT authentication**.
Every user registers, logs in, and can only see and change **their own** tasks.

## Features

- Register and login with email + password (passwords are hashed, never stored as plain text)
- JWT bearer tokens for protected endpoints
- Full CRUD for tasks (title, description, priority, status, due date)
- Filter by status and priority, search by text, sort, and pagination
- Input validation and clear HTTP status codes (400, 401, 404, 409)
- Swagger UI for testing the API in the browser

## Tech stack

| Area | Technology |
|------|------------|
| Framework | ASP.NET Core 8 Web API |
| Database | SQLite (default), easy to switch to SQL Server / Azure SQL |
| ORM | Entity Framework Core 8 |
| Auth | JWT Bearer + ASP.NET Core `PasswordHasher` |
| Docs | Swagger / OpenAPI (Swashbuckle) |

## Architecture

```
Controllers   ->  Services        ->  Repositories   ->  AppDbContext (EF Core)
(HTTP only)       (business logic)    (database queries)
```

- **Controllers** receive requests and return HTTP responses.
- **Services** contain the logic (hash password, create token, map to DTOs).
- **Repositories** are the only place that talks to the database.
- Each layer depends on an **interface** (`ITaskService`, `ITaskRepository`, ...) and they are connected with **dependency injection** in `Program.cs`.
- **DTOs** separate what the API sends and receives from the database models.

```
src/TaskManager.Api
├── Controllers     AuthController, TasksController
├── Services        AuthService, TaskService, TokenService (+ interfaces)
├── Repositories    UserRepository, TaskRepository (+ interfaces)
├── Models          User, TaskItem
├── DTOs            request and response classes
├── Data            AppDbContext
└── Program.cs      configuration and DI
```

## How to run

You need the **.NET 8 SDK** (or newer) and Visual Studio 2022+ (or any editor).

1. Open `TaskManager.sln` in Visual Studio.
2. Press **F5**. The browser opens Swagger UI. The SQLite database file is created automatically.

Or from a terminal:

```bash
cd src/TaskManager.Api
dotnet run
```

### Try it in Swagger

1. `POST /api/auth/register` with `{ "email": "me@example.com", "password": "secret123" }`
2. Copy the `token` from the response.
3. Click **Authorize** (top right) and paste the token.
4. Use the `/api/tasks` endpoints.

## Endpoints

| Method | URL | Description | Auth |
|--------|-----|-------------|------|
| POST | `/api/auth/register` | Create an account, returns a token | No |
| POST | `/api/auth/login` | Log in, returns a token | No |
| GET | `/api/tasks` | List my tasks (filter, search, sort, pages) | Yes |
| GET | `/api/tasks/{id}` | Get one task | Yes |
| POST | `/api/tasks` | Create a task | Yes |
| PUT | `/api/tasks/{id}` | Update a task | Yes |
| DELETE | `/api/tasks/{id}` | Delete a task | Yes |

Example list query:

```
GET /api/tasks?status=Todo&priority=High&search=report&sortBy=dueDate&desc=false&page=1&pageSize=10
```

## Configuration and secrets

- `appsettings.Development.json` has a **dev-only** JWT key so the project runs immediately.
- **Do not use that key in production.** Set your own long random key with User Secrets:

```bash
cd src/TaskManager.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "put-a-long-random-text-here-at-least-32-chars"
```

- On Azure, set `Jwt__Key` and `ConnectionStrings__Default` in **App Service > Environment variables**.

## Switch to SQL Server / Azure SQL

1. Replace the package `Microsoft.EntityFrameworkCore.Sqlite` with `Microsoft.EntityFrameworkCore.SqlServer`.
2. In `Program.cs` change `options.UseSqlite(...)` to `options.UseSqlServer(...)`.
3. Put your SQL Server connection string in `ConnectionStrings:Default`.

## Possible next steps

- EF Core migrations instead of `EnsureCreated()`
- Unit tests with xUnit
- Task categories / tags
- Docker + GitHub Actions (CI/CD)
- Deploy to Azure App Service
