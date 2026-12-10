# .NET API testing sample

Small ASP.NET Core API demonstrating xUnit unit tests, Moq-based mocked dependencies, `WebApplicationFactory<Program>` HTTP tests, and SQLite file-backed integration tests.

## Run locally

```powershell
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
dotnet run --project src/NetTest.Api
```

The API exposes `GET /api/todos`, `GET /api/todos/{id}`, and `POST /api/todos`. The default database is `todos.db`; set `ConnectionStrings__Todos` to use another SQLite database.

## CI

`.github/workflows/ci.yml` runs restore, build, and all tests on every push and pull request. It needs no secrets or external services.
