namespace EFOptimisticConcurrencyExample.Models;

public class ProductSqlServer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }

    //[Timestamp] // .IsRowVersion() in EF configuration
    public byte[] Version { get; set; } = default!;
}

public class ProductPostgreSql
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }

    //[Timestamp] // .IsRowVersion() in EF configuration
    public uint Version { get; set; } = default!;
}