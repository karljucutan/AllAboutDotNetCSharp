# EFOptimisticConcurrencyExample

This project demonstrates optimistic concurrency handling in .NET 9 using both SQL Server and PostgreSQL, orchestrated with Aspire.

## How to Run

- **Start the solution using the `AllAboutDotnetCsharp.AppHost` project.**
  - This is required because the API depends on SQL Server and PostgreSQL containers, which are managed by Aspire.
- **No manual database setup or migration steps are needed.**
  - All required EF Core migrations are already included in the project.
  - Migrations are applied automatically at application startup in development mode—just run the app and the databases will be up to date.

## API Endpoints

- SQL Server:
  - `POST /sqlserver/products`
  - `GET /sqlserver/products/{id}`
  - `PUT /sqlserver/products/{id}`
- PostgreSQL:
  - `POST /postgres/products`
  - `GET /postgres/products/{id}`
  - `PUT /postgres/products/{id}`

You can use Scalar UI (`/scalar`) for interactive API testing. example: https://localhost:7256/scalar/

## Testing Concurrency

1. Fetch a product in two different browser tabs or API clients.
2. Update the product in one tab.
3. Try to update the product in the other tab using the original version value.
4. If both requests fetch the product and then try to update it concurrently, the first update will succeed. The second update, using the now-outdated version value, will receive a 409 Conflict response due to a concurrency conflict.