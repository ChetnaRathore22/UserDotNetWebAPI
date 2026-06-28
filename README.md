# User Management API (.NET)

A RESTful user management API built with ASP.NET Core (.NET 10). It provides
full CRUD endpoints for managing users, request validation, and custom
logging and authentication middleware.

## Features

- **CRUD endpoints** — create, read, update, and delete users.
- **Validation** — only valid user data is processed (name, email format, age range, unique email).
- **Middleware** — request-logging middleware and API-key authentication middleware.
- **Swagger UI** — interactive OpenAPI docs with API-key authorization (development only).
- **In-memory store** — seeded with sample data; no database setup required.

## Project structure

```
UserManagementApi/
├── Controllers/
│   └── UsersController.cs          # CRUD endpoints
├── Middleware/
│   ├── RequestLoggingMiddleware.cs # logs method, path, status, timing
│   └── ApiKeyAuthMiddleware.cs     # X-Api-Key authentication for /api routes
├── Models/
│   ├── User.cs                     # domain model
│   └── UserDtos.cs                 # request DTOs with validation attributes
├── Services/
│   ├── IUserService.cs
│   └── InMemoryUserService.cs      # thread-safe in-memory store
├── Program.cs                      # app + middleware pipeline wiring
├── appsettings.json                # contains the ApiKey setting
└── UserManagementApi.http          # sample requests
```

## Running the project

```bash
dotnet run
```

The API listens on the URL shown in the console (e.g. `http://localhost:5112`).

### Swagger UI

In development, interactive API docs are available at:

```
/swagger
```

Click **Authorize** and enter the API key (`secret-api-key`) to call the
protected `/api/*` endpoints directly from the browser.

## Authentication

All `/api/*` routes require an API key. Send it in the `X-Api-Key` header.
The default development key is `secret-api-key` (configurable via the
`ApiKey` setting in `appsettings.json` or an environment variable).

The `/health` endpoint is public and requires no key.

## Endpoints

| Method | Route             | Description          |
|--------|-------------------|----------------------|
| GET    | `/health`         | Health check         |
| GET    | `/api/users`      | List all users       |
| GET    | `/api/users/{id}` | Get a single user    |
| POST   | `/api/users`      | Create a user        |
| PUT    | `/api/users/{id}` | Update a user        |
| DELETE | `/api/users/{id}` | Delete a user        |

### Example: create a user

```bash
curl -X POST http://localhost:5000/api/users \
  -H "X-Api-Key: secret-api-key" \
  -H "Content-Type: application/json" \
  -d '{ "name": "Grace Hopper", "email": "grace@example.com", "age": 45 }'
```

## Validation rules

- `Name` — required, 2–100 characters.
- `Email` — required, valid email format, must be unique.
- `Age` — integer between 0 and 150.

Invalid requests return `400 Bad Request` with details; duplicate emails
return `409 Conflict`.

## Debugging with Copilot

This project was iteratively written and debugged with the help of an AI
coding assistant (e.g. GitHub Copilot) — used to scaffold the controller,
validation attributes, and middleware, and to track down issues during
development.
