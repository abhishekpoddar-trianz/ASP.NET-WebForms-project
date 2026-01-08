# Films Application

A modern ASP.NET Core 8 application for managing films and actors, migrated from ASP.NET Web Forms.

## Architecture

This application follows Clean Architecture principles with the following layers:

- **Films.Domain**: Contains domain entities, interfaces, and business rules
- **Films.Application**: Contains business logic, services, and DTOs
- **Films.Infrastructure**: Contains data access implementation with Entity Framework Core
- **Films.Web**: Contains the presentation layer with Razor Pages

## Technologies Used

- .NET 8
- ASP.NET Core Razor Pages
- Entity Framework Core 8
- SQL Server
- Serilog for logging
- xUnit for testing
- FluentAssertions for assertions
- Moq for mocking

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)

## Getting Started

1. **Restore packages**:
   ```bash
   dotnet restore Films.sln
   ```

2. **Update database connection string** in `src/Films.Web/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FilmsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Apply database migrations** (if needed):
   ```bash
   cd src/Films.Infrastructure
   dotnet ef migrations add InitialCreate --startup-project ../Films.Web
   dotnet ef database update --startup-project ../Films.Web
   ```

4. **Run the application**:
   ```bash
   cd src/Films.Web
   dotnet run
   ```

5. **Access the application**:
   Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

## Running Tests

Run unit tests:
```bash
dotnet test tests/Films.UnitTests
```

Run integration tests:
```bash
dotnet test tests/Films.IntegrationTests
```

Run all tests:
```bash
dotnet test Films.sln
```

## Project Structure

```
Films/
├── src/
│   ├── Films.Domain/          # Domain entities and interfaces
│   ├── Films.Application/     # Business logic and services
│   ├── Films.Infrastructure/  # Data access and repositories
│   └── Films.Web/            # Razor Pages UI
├── tests/
│   ├── Films.UnitTests/       # Unit tests
│   └── Films.IntegrationTests/ # Integration tests
└── docs/                      # Documentation
```

## Features

- **Film Management**: Create, read, update, and delete films
- **Actor Management**: Create, read, update, and delete actors
- **Clean Architecture**: Separation of concerns with clear layer boundaries
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Built-in .NET Core DI container
- **Logging**: Structured logging with Serilog
- **Testing**: Comprehensive unit and integration tests

## Migration Notes

This application was migrated from ASP.NET Web Forms 4.6 to ASP.NET Core 8. Key changes include:

- Replaced Entity Framework 6 with Entity Framework Core 8
- Migrated Web Forms pages to Razor Pages
- Converted Web.config to appsettings.json
- Replaced System.Web dependencies with ASP.NET Core equivalents
- Implemented clean architecture with proper separation of concerns
- Added modern async/await patterns throughout
- Implemented proper error handling and logging

## License

This project is for educational and demonstration purposes.
