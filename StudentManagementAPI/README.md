# Practical 10 – Student Management REST API (ASP.NET Core)

**Rishi Mahara (92420103005) – Batch A – 01CE1523 .NET Technologies**

ASP.NET Core 8 Web API showing project structure, custom middleware and REST endpoints.

## Project Structure
```
StudentManagementAPI/
├── Controllers/StudentsController.cs        (REST API endpoints)
├── Middleware/RequestLoggingMiddleware.cs   (logs request + time taken)
├── Middleware/ExceptionHandlingMiddleware.cs(global JSON error handler)
├── Models/Student.cs                        (model + validation)
├── Services/IStudentService.cs, StudentService.cs (business logic / data)
├── Properties/launchSettings.json
├── appsettings.json
├── Program.cs                               (DI + middleware pipeline)
└── StudentManagementAPI.http                (ready-made test requests)
```

## Run
```
dotnet restore
dotnet run
```
Open http://localhost:5080/swagger

## Endpoints
| Method | URL | Purpose |
|---|---|---|
| GET | /api/students | All students (optional `?department=CE`) |
| GET | /api/students/{id} | One student |
| POST | /api/students | Add student |
| PUT | /api/students/{id} | Update student |
| DELETE | /api/students/{id} | Delete student |
| GET | /api/error-test | Tests exception middleware |
