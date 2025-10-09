var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sql");

var postgres = builder.AddPostgres("postgres");

var sqlEfOptimisticDb = sqlServer.AddDatabase("EFOptimisticConcurrencyExampleSql");
var postgresEfOptimisticDb = postgres.AddDatabase("EFOptimisticConcurrencyExamplePostgres");

builder.AddProject<Projects.EFOptimisticConcurrencyExample>("efoptimisticconcurrencyexample")
    .WithReference(sqlEfOptimisticDb).WaitFor(sqlEfOptimisticDb)
    .WithReference(postgresEfOptimisticDb).WaitFor(postgresEfOptimisticDb);

builder.Build().Run();
