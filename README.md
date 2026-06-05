# Task Manager API

A RESTful Web API built with ASP.NET Core Minimal APIs and Entity Framework Core for managing tasks, users, priorities, categories, and completion statuses.

I built this project to learn ASP.NET Core and Entity Framework Core while practicing how to create a REST API for managing tasks and users.

## Features
- Create, read, update, and delete tasks
- Create and manage users
- Assign tasks to users
- Set task priorities
- Track task completion status
- Manage task categories
- Maintains relationships between users and tasks
- Supports assigning tasks to specific users
- Input validation using Data Annotations
- DTO-based API design
- Entity Framework Core integration
- Asynchronous database operations
- Proper HTTP status code responses
## Technologies Used
- C#
- ASP.NET Core Minimal APIs
- Entity Framework Core
- In-Memory Database
- Swagger / OpenAPI
- Git & GitHub
## Project Structure
- TaskManagerAPI
- Endpoints
- Data
- DTOs
- Models
- Program.cs
## API Endpoints
- Tasks
- Method	Endpoint	Description
- GET	/tasks	Get all tasks
- GET	/tasks/{id}	Get a task by ID
- POST	/tasks	Create a new task
- PUT	/tasks/{id}	Update an existing task
- DELETE	/tasks/{id}	Delete a task
## Users
- Method	Endpoint	Description
- GET	/users	Get all users
- GET	/users/{id}	Get a user by ID
- POST	/users	Create a user
- PUT	/users/{id}	Update a user
- DELETE	/users/{id}	Delete a user
## Validation
The API uses Data Annotation validation to ensure valid request data.

### Examples include:
- Required fields
- String length restrictions
- Numeric range validation
- User existence checks before task creation
- Running the Project
## Prerequisites
- .NET 8 SDK (or your version)
- Visual Studio 2022 or Visual Studio Code
## Installation
1. Clone the repository:
git clone https://github.com/YOUR_USERNAME/task-manager-api.git

2. Navigate to the project folder:
cd task-manager-api

3. Run the application:
dotnet run

4. Open Swagger in your browser:
https://localhost:xxxx/swagger
(Replace xxxx with the port shown in the console.)

## Future Improvements
- SQL Server integration
- Authentication and authorization
- Task filtering and search
- Pagination
- Unit testing
- Logging

## What I Learned
- Through this project I practiced:
- Designing RESTful APIs
- Working with Entity Framework Core
- Implementing DTOs
- Handling validation and error responses
- Using asynchronous programming with C#
- Managing relationships between entities
