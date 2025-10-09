using EFOptimisticConcurrencyExample.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFOptimisticConcurrencyExample.Data.SqlServer;

// add migration
// dotnet ef migrations add Initial --context SqlServerAppDbContext --output-dir Data/SqlServer/Migrations
public class SqlServerAppDbContext : DbContext
{
    public SqlServerAppDbContext(DbContextOptions<SqlServerAppDbContext> options)
        : base(options) { }

    public DbSet<ProductSqlServer> Products => Set<ProductSqlServer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductSqlServerConfiguration());
    }
}

public class ProductSqlServerConfiguration : IEntityTypeConfiguration<ProductSqlServer>
{
    public void Configure(EntityTypeBuilder<ProductSqlServer> builder)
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