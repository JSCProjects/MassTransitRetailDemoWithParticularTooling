using System.Reflection;
using MassTransit;
using Messages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MT.Client;

public class Program
{
    private static IHost host;
    
    public static async Task Main(string[] args)
    {
        host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, configurationBuilder) =>
            {
                configurationBuilder
                    .AddUserSecrets(Assembly.GetExecutingAssembly())
                    .AddEnvironmentVariables();
            })
            .ConfigureServices((hostContext, services) =>
            {
                services.AddMassTransit(x =>
                {
                    x.UsingAzureServiceBus((_, cfg) =>
                    {
                        cfg.Host(hostContext.Configuration.GetConnectionString("ServiceBus"));
                    });
                });
            })
            .Build();
            
            await host.StartAsync();
            
            await RunLoop();
    }
    
    private static readonly ILogger<Program> logger =
        LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
        }).CreateLogger<Program>();
    
    static async Task RunLoop()
    {
        using var scope = host.Services.CreateScope();
        var sendEndpointProvider = scope.ServiceProvider.GetRequiredService<ISendEndpointProvider>();
        var sendEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri("queue:mt.Sales.PlaceOrderCommand"));
        
        while (true)
        {
            logger.LogInformation("Press 'P' to place an order, or 'Q' to quit.");
            var key = Console.ReadKey();
            Console.WriteLine();

            switch (key)
            {
                case { Key: ConsoleKey.P }:
                    // Instantiate the command
                    var command = new PlaceOrderCommand
                    {
                        OrderId = Guid.NewGuid().ToString()
                    };
                    
                    // Send the command
                    logger.LogInformation("Sending PlaceOrder command, OrderId = {OrderId}", command.OrderId);
                    await sendEndpoint.Send(command);


                    break;

                case { Key: ConsoleKey.Q }:
                    return;

                default:
                    logger.LogInformation("Unknown input. Please try again.");
                    break;
            }
        }
    }
}