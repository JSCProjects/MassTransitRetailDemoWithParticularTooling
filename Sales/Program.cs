using System;
using Messages;
using Microsoft.Extensions.Hosting;
using NServiceBus;

Console.Title = "Sales";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Sales");

endpointConfiguration.UseSerialization<SystemJsonSerializer>();

// endpointConfiguration.UseTransport<LearningTransport>();
var transport = new AzureServiceBusTransport(Constants.ConnectionString, TopicTopology.Default);
endpointConfiguration.UseTransport(transport);
endpointConfiguration.EnableInstallers(); 
endpointConfiguration.AuditProcessedMessagesTo("audit");

#region NoDelayedRetries
var recoverability = endpointConfiguration.Recoverability();
recoverability.Delayed(delayed => delayed.NumberOfRetries(0));
#endregion


// Console.WriteLine("Press any key, the application is starting");
// Console.ReadKey();
// Console.WriteLine("Starting...");

builder.UseNServiceBus(endpointConfiguration);
await builder.Build().RunAsync();
