# All About .NET C#

This repository contains various .NET C# example projects demonstrating different concepts and patterns.

## Projects Overview

### YieldExample
A standalone console application that demonstrates the `yield` keyword and smart enum pattern in C#. This project has no dependencies and can be run independently.

**How to Run:**
```bash
dotnet run --project YieldExample/YieldExample.csproj
```

### EFOptimisticConcurrencyExample
A web API project that demonstrates optimistic concurrency handling using Entity Framework Core with both SQL Server and PostgreSQL. This project requires the Aspire AppHost to run.

**How to Run:**
1. Start the solution using the `AllAboutDotnetCsharp.AppHost` project:
   ```bash
   dotnet run --project AllAboutDotnetCsharp.AppHost/AllAboutDotnetCsharp.AppHost.csproj
   ```
2. The AppHost will automatically:
   - Start SQL Server and PostgreSQL containers
   - Apply EF Core migrations
   - Launch the EFOptimisticConcurrencyExample API

For more details about this project, see [EF/EFOptimisticConcurrencyExample/readme.md](EF/EFOptimisticConcurrencyExample/readme.md)

## Running with Aspire AppHost

The **AllAboutDotnetCsharp.AppHost** project uses .NET Aspire to orchestrate the following:
- SQL Server container
- PostgreSQL container
- EFOptimisticConcurrencyExample API (with automatic database migrations)

To run projects that require Aspire:
```bash
dotnet run --project AllAboutDotnetCsharp.AppHost/AllAboutDotnetCsharp.AppHost.csproj
```

The Aspire dashboard will be available at the URL shown in the console output, providing monitoring and management capabilities.

## Project Dependencies

| Project | Requires Aspire AppHost | Can Run Standalone |
|---------|------------------------|-------------------|
| YieldExample | ❌ No | ✅ Yes |
| EFOptimisticConcurrencyExample | ✅ Yes | ❌ No |

## Prerequisites

- .NET 9 SDK or later
- Docker Desktop (required for Aspire-based projects)
- Visual Studio 2022 or Visual Studio Code (optional)

## Building the Solution

To build the entire solution:
```bash
dotnet build AllAboutDotNetCSharp.sln
```

## Notes

- Projects that use Aspire require Docker Desktop to be running
- Standalone projects like YieldExample do not require any external dependencies
- Database migrations for EF projects are applied automatically at startup in development mode
