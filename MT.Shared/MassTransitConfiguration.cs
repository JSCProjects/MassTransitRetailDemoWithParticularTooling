using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using MT.Shared.Auditing;

namespace MT.Shared;

public static class MassTransitConfiguration
{
    /// <summary>
    /// Configures MassTransitConfiguration in an application.
    /// </summary>
    public static IHostApplicationBuilder ConfigureMassTransit(this IHostApplicationBuilder builder, bool enableObserver = true)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        if (enableObserver)
        {
            services.AddConsumeObserver<AuditConsumeObserver>(_ => new AuditConsumeObserver(configuration.GetConnectionString("ServiceBus")));
        }
        
        var messageHandlingAssembly = Assembly.GetEntryAssembly()!;

        services.AddMassTransit(x =>
        {
            x.AddServiceBusMessageScheduler();
           
            x.AddConfigureEndpointsCallback(
                (_, _, configurator) =>
                {
                    if (configurator is not IServiceBusReceiveEndpointConfigurator cfg)
                    {
                        return;
                    }

                    cfg.UseJsonSerializer();

                    cfg.LockDuration = TimeSpan.FromSeconds(60);

                    cfg.ConfigureDeadLetterQueueDeadLetterTransport();
                    cfg.ConfigureDeadLetterQueueErrorTransport();
                }
            );

            x.AddConsumers(messageHandlingAssembly);

            x.UsingAzureServiceBus(
                (context, configure) =>
                {
                    configure.UseJsonSerializer();
                    
                    configure.UseServiceBusMessageScheduler();
                    
                    configure.ConfigureEndpoints(
                        context,
                        new DefaultEndpointNameFormatter($"{messageHandlingAssembly.GetName().Name}." )
                    );
                    
                    configure.Host(configuration.GetConnectionString("ServiceBus"));
                }
            );
        });

        return builder;
    }
}
