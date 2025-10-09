using EFOptimisticConcurrencyExample.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFOptimisticConcurrencyExample.Data.Postgres;

// add migration
// dotnet ef migrations add Initial --context PostgresAppDbContext --output-dir Data/Postgres/Migrations
public class PostgresAppDbContext : DbContext
{
    public PostgresAppDbContext(DbContextOptions<PostgresAppDbContext> options)
        : base(options) { }

    public DbSet<ProductPostgreSql> Products => Set<ProductPostgreSql>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductPostgreSqlConfiguration());
    }
}

public class ProductPostgreSqlConfiguration : IEntityTypeConfiguration<ProductPostgreSql>
{
    public void Configure(EntityTypeBuilder<ProductPostgreSql> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired();

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.Version)
            .IsRowVersion();
    }
}