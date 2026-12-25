# MyTasks API

A RESTful API for managing tasks, built with ASP.NET Core and Entity Framework Core on .NET 10.

[![CI](https://github.com/engkhalildahood/MyTask/actions/workflows/ci.yml/badge.svg)](https://github.com/engkhalildahood/MyTask/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-6D4D60)
![SQL Server](https://img.shields.io/badge/SQL_Server-A3663F)

## Features

- Create, read, update and delete tasks
- List completed or pending tasks
- Search tasks by title
- Input validation with clear error messages
- Correct HTTP status codes: `200`, `201`, `204`, `400` and `404`

## Architecture

```mermaid
flowchart LR
    Client --> API["API<br/>TasksController"]
    API --> App["Application<br/>ITaskService, DTOs"]
    Infra["Infrastructure<br/>TaskService, AppDbContext"] -. implements .-> App
    Infra --> Domain["Domain<br/>TaskItem"]
    Infra --> DB[(SQL Server)]
```

| Project | Responsibility |
|---|---|
| `Domain` | The `TaskItem` entity |
| `MyTasks.Application` | DTOs and the `ITaskService` interface |
| `MyTasks.Infrastructure` | `AppDbContext`, migrations and the `TaskService` implementation |
| `MyTask` | Controllers, dependency injection and configuration |
| `MyTasks.Tests` | xUnit tests for the service and the validation rules |

The controller depends on `ITaskService`, not on the database, so the data access can change without touching the endpoints.

## Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get a task by ID |
| POST | `/api/tasks` | Create a task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |
| GET | `/api/tasks/completed` | Get completed tasks |
| GET | `/api/tasks/not-completed` | Get pending tasks |
| GET | `/api/tasks/search?title=Learn` | Search tasks by title |

### Example

```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Learn EF Core",
  "description": "Finish the migrations chapter"
}
```

Response: `201 Created`

```json
{
  "id": 1,
  "title": "Learn EF Core",
  "description": "Finish the migrations chapter",
  "isCompleted": false,
  "createdAt": "2026-11-24T12:00:00Z"
}
```

## Getting started

You need the .NET 10 SDK and SQL Server.

1. Clone the repository:
   ```bash
   git clone https://github.com/engkhalildahood/MyTask.git
   ```
2. Update the connection string in `MyTask/appsettings.Development.json` if needed.
3. Create the database from the Package Manager Console in Visual Studio:
   ```powershell
   Update-Database -Project MyTasks.Infrastructure -StartupProject MyTask
   ```
4. Run the `MyTask` project.

## Tests

```bash
dotnet test MyTasks.Tests
```

The tests cover creating, reading, updating, deleting, filtering and searching tasks. They also check missing IDs and the exact limits of the validation rules. GitHub Actions builds the solution and runs them on every push and pull request.
