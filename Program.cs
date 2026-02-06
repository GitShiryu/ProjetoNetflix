using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Cosmos;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.ConfigureServices(services =>
{
    services.AddApplicationInsightsTelemetryWorkerService();
    services.ConfigureFunctionsApplicationInsights();

    // Aqui é a parte que você já instalou o CosmosClient
    services.AddSingleton(s =>
    {
        string connectionString = Environment.GetEnvironmentVariable("CosmoDBConnection");
        return new CosmosClient(connectionString);
    });
});

var host = builder.Build();
host.Run();