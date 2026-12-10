Task Manager API

A REST API for managing personal tasks, built with ASP.NET Core 8, Entity Framework Core and JWT authentication, extended with Role-Based Access Control (RBAC) and an Admin-to-User query workflow. Every user registers, logs in, and can manage their own tasks, while privileged Admin users can send and search queries targeting users.

Features

Register and login with email + password (passwords are hashed, never stored as plain text)

JWT bearer tokens with Role claims for protected endpoints and role-based authorization (User / Admin)

Full CRUD for tasks (title, description, priority, status, due date)

Filter by status and priority, search by text, sort, and pagination

Admin-to-user query messaging: send queries to specific users and search/inspect queries

User-facing query endpoints for authenticated users to view their received queries

Input validation and clear HTTP status codes (400, 401, 403, 404, 409)

Swagger UI for testing the API in the browser

Tech stack

Area

Technology

Framework

ASP.NET Core 8 Web API

Database

SQLite (default), easy to switch to SQL Server / Azure SQL

ORM

Entity Framework Core 8

Auth

JWT Bearer + ASP.NET Core PasswordHasher + Role Claims

Docs

Swagger / OpenAPI (Swashbuckle)

Architecture

Controllers  ->  Services  ->  Repositories  ->  AppDbContext (EF Core)
(HTTP only)     (business logic)  (database queries)


Controllers receive requests, enforce authorization/roles, and return HTTP responses.

Services contain the business logic (hash password, issue token with role claim, map entities to/from DTOs).

Repositories encapsulate data access and database queries via AppDbContext.

Each layer depends on interfaces (ITaskService, ITaskRepository, IUserQueryService, IUserQueryRepository, ...) wired up with dependency injection in Program.cs.

DTOs separate request/response contracts from database entities (SendQueryRequest, UserQueryResponse, UserQuerySearchRequest, etc.).

src/TaskManager.Api/
├── Controllers     AuthController, TasksController, AdminQueriesController, MyQueriesController
├── Services        AuthService, TaskService, TokenService, UserQueryService (+ interfaces)
├── Repositories    UserRepository, TaskRepository, UserQueryRepository (+ interfaces)
├── Models          User, UserRole, TaskItem, UserQuery
├── DTOs            request and response classes
├── Data            AppDbContext
└── Program.cs      configuration, auth/RBAC policies, and DI


How to run

You need the .NET 8 SDK (or newer) and Visual Studio 2022+ (or any editor).

Open TaskManager.sln in Visual Studio.

Press F5. The browser opens Swagger UI. The SQLite database file is created automatically.

Or from a terminal:

cd src/TaskManager.Api
dotnet run


Elevating a user to Admin

There is no public admin self-registration endpoint. To test Admin endpoints locally:

Register a normal user via POST /api/auth/register.

In the SQLite database (Users table), set that user's Role column to 1 (Admin).

Call POST /api/auth/login again with that account to get a fresh JWT token containing the Admin role claim.

Try it in Swagger

POST /api/auth/register with { "email": "me@example.com", "password": "secret123" }.

Copy the token from the response.

Click Authorize (top right) and paste the token.

Use the /api/tasks and query endpoints according to your user role.

Endpoints

Method

URL

Description

Auth / Role

POST

/api/auth/register

Create an account, returns a token

Public

POST

/api/auth/login

Log in, returns a token

Public

GET

/api/tasks

List my tasks (filter, search, sort, pages)

Auth (User / Admin)

GET

/api/tasks/{id}

Get one task

Auth (User / Admin)

POST

/api/tasks

Create a task

Auth (User / Admin)

PUT

/api/tasks/{id}

Update a task

Auth (User / Admin)

DELETE

/api/tasks/{id}

Delete a task

Auth (User / Admin)

POST

/api/admin/queries

Send a query to a target user

Auth (Admin)

GET

/api/admin/queries

Search/list queries

Auth (Admin)

GET

/api/my-queries

List queries received by the current user

Auth (User / Admin)

Example list query:

GET /api/tasks?status=Todo&priority=High&search=report&sortBy=dueDate&desc=false&page=1&pageSize=10


Configuration and secrets

appsettings.Development.json has a dev-only JWT key so the project runs immediately.

Do not use that key in production. Set your own long random key with User Secrets:

cd src/TaskManager.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "put-a-long-random-text-here-at-least-32-chars"


On Azure, set Jwt__Key and ConnectionStrings__Default in App Service > Environment variables.

Switch to SQL Server / Azure SQL

Replace the package Microsoft.EntityFrameworkCore.Sqlite with Microsoft.EntityFrameworkCore.SqlServer.

In Program.cs change options.UseSqlite(...) to options.UseSqlServer(...).

Put your SQL Server connection string in ConnectionStrings:Default.

Possible next steps

EF Core migrations instead of EnsureCreated()

Unit and integration tests for RBAC and query services

Query status/read tracking or replies between users and admins

Docker + GitHub Actions (CI/CD)

Deploy to Azure App Service
