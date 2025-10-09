using EFOptimisticConcurrencyExample.Data.Postgres;
using EFOptimisticConcurrencyExample.Data.SqlServer;
using EFOptimisticConcurrencyExample.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddSqlServerDbContext<SqlServerAppDbContext>("EFOptimisticConcurrencyExampleSql");
builder.AddNpgsqlDbContext<PostgresAppDbContext>("EFOptimisticConcurrencyExamplePostgres");

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Apply migrations if in Development
if (app.Environment.IsDevelopment())
{
    // Apply SQL Server migrations
    using (var scope = app.Services.CreateScope())
    {
        var sqlDb = scope.ServiceProvider.GetRequiredService<SqlServerAppDbContext>();
        await sqlDb.Database.MigrateAsync();

        var pgDb = scope.ServiceProvider.GetRequiredService<PostgresAppDbContext>();
        await pgDb.Database.MigrateAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

MapProductEndpoints();

app.Run();


void MapProductEndpoints()
{
    // SQL Server 
    app.MapPost("/sqlserver/products",
        async ([FromBody] ProductSqlServerDto input, [FromServices] SqlServerAppDbContext db) =>
        {
            var product = new ProductSqlServer
            {
                Name = input.Name,
                Price = input.Price
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/sqlserver/products/{product.Id}", product);
        });

    app.MapGet("/sqlserver/products/{id:int}",
        async (int id, [FromServices] SqlServerAppDbContext db) =>
        {
            var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        });

    app.MapPut("/sqlserver/products/{id:int}",
        async (int id, [FromBody] ProductSqlServerDto input, [FromServices] SqlServerAppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product is null)
                return Results.NotFound();

            product.Name = input.Name;
            product.Price = input.Price;

            try
            {
                await db.SaveChangesAsync();
                return Results.NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                var entry = ex.Entries[0];
                var databaseValues = await entry.GetDatabaseValuesAsync();
                var currentProduct = databaseValues?.ToObject() as ProductSqlServer;

                // Notify the user that a concurrency conflict occurred
                // Provide the current database values and the attempted values
                // This lets the client/UI decide how to resolve the conflict like for example:
                // - refresh the data and retry
                // - merge conflict (choose which values to keep) 
                return Results.Conflict(new
                {
                    message = "Concurrency conflict detected.",
                    current = currentProduct,
                    attempted = input
                });
            }
        });

    // PostgreSQL
    app.MapPost("/postgres/products",
        async ([FromBody] ProductPostgreSqlDto input, [FromServices] PostgresAppDbContext db) =>
        {
            var product = new ProductPostgreSql
            {
                Name = input.Name,
                Price = input.Price
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/postgres/products/{product.Id}", product);
        });

    app.MapGet("/postgres/products/{id:int}",
        async (int id, [FromServices] PostgresAppDbContext db) =>
        {
            var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        });

    app.MapPut("/postgres/products/{id:int}",
        async (int id, [FromBody] ProductPostgreSqlDto input, [FromServices] PostgresAppDbContext db) =>
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product is null)
                return Results.NotFound();

            product.Name = input.Name;
            product.Price = input.Price;

            try
            {
                await db.SaveChangesAsync();
                return Results.NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                var entry = ex.Entries[0];
                var databaseValues = await entry.GetDatabaseValuesAsync();
                var currentProduct = databaseValues?.ToObject() as ProductPostgreSql;

                // Notify the user that a concurrency conflict occurred
                // Provide the current database values and the attempted values
                // This lets the client/UI decide how to resolve the conflict like for example:
                // - refresh the data and retry
                // - merge conflict (choose which values to keep) 
                return Results.Conflict(new
                {
                    message = "Concurrency conflict detected.",
                    current = currentProduct,
                    attempted = input
                });
            }
        });
}