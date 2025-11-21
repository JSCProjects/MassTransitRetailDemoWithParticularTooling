using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using MT.Shared;

var builder = Host.CreateApplicationBuilder(args);

builder
    .ConfigureMassTransit();

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables()
    .AddUserSecrets<Program>();

var host = builder.Build();
await host.RunAsync();