using MassTransit;
using Messages;
using Microsoft.Extensions.Logging;

namespace MT.Shipping.Consumers;

public class OrderBilledEventConsumer(ILogger<OrderBilledEventConsumer> logger) : IConsumer<OrderBilledEvent>
{
    public Task Consume(ConsumeContext<OrderBilledEvent> context)
    {
        logger.LogInformation("Received OrderBilled, OrderId = {OrderId} - Should we ship now?", context.Message.OrderId);
        
        return Task.CompletedTask;
    }
}