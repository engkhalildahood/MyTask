# MyTasks API

A Task Management RESTful API built with ASP.NET Core.

## Technologies
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server

## Architecture
The solution follows a layered architecture:
- **Domain:** Contains the TaskItem entity.
- **Application:** Contains DTOs and service interfaces.
- **Infrastructure:** Handles database access and service implementation.
- **API:** Exposes RESTful endpoints.

## Features
- Create, read, update, and delete tasks.
- Get completed and pending tasks.
- Search tasks by title.
- Input validation.

## Database Setup
1. Make sure SQL Server is installed.
2. Update the connection string in `appsettings.Development.json` if needed.
3. Run the database migration using Package Manager Console:

   `Update-Database -Project MyTasks.Infrastructure -StartupProject MyTask`

## Run the Project
Open the solution in Visual Studio and run the `MyTask` API project.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create a task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |
| GET | `/api/tasks/completed` | Get completed tasks |
| GET | `/api/tasks/not-completed` | Get pending tasks |
| GET | `/api/tasks/search?title=Learn` | Search tasks by title |