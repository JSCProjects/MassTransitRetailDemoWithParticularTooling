using Microsoft.Extensions.Hosting;
using NServiceBus;
using System;
using Messages;

Console.Title = "Shipping";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Shipping");

endpointConfiguration.UseSerialization<SystemJsonSerializer>();

// endpointConfiguration.UseTransport<LearningTransport>();

var transport = new AzureServiceBusTransport(Constants.ConnectionString, TopicTopology.Default);
endpointConfiguration.UseTransport(transport);
endpointConfiguration.EnableInstallers(); 
endpointConfiguration.AuditProcessedMessagesTo("audit");

// Console.WriteLine("Press any key, the application is starting");
// Console.ReadKey();
// Console.WriteLine("Starting...");

builder.UseNServiceBus(endpointConfiguration);
await builder.Build().RunAsync();
