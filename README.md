# All About .NET C#

This repository contains various .NET C# example projects demonstrating different concepts and patterns.

## Projects Overview

### YieldExample
A standalone console application that demonstrates the `yield` keyword and smart enum pattern in C#. This project has no dependencies and can be run independently.


### EFOptimisticConcurrencyExample
A web API project that demonstrates optimistic concurrency handling using Entity Framework Core with both SQL Server and PostgreSQL. This project requires the Aspire AppHost to run.


## Running with Aspire AppHost

The **AllAboutDotnetCsharp.AppHost** project uses .NET Aspire to orchestrate the following:
- SQL Server container
- PostgreSQL container
- EFOptimisticConcurrencyExample API (with automatic database migrations)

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

## Notes

- Projects that use Aspire require Docker Desktop to be running
- Standalone projects like YieldExample do not require any external dependencies
- Database migrations for EF projects are applied automatically at startup in development mode
