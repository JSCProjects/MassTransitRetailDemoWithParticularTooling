using MassTransit;
using Messages;
using Microsoft.Extensions.Logging;

namespace MT.Billing.Consumers;

public class OrderPlacedEventConsumer(ILogger<OrderPlacedEvent> logger) : IConsumer<OrderPlacedEvent>
{
    public Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        logger.LogInformation("Received OrderPlaced, OrderId = {OrderId} - Charging credit card...", context.Message.OrderId);
        var orderBilled = new OrderBilledEvent
        {
            OrderId = context.Message.OrderId
        };
        return context.Publish(orderBilled);
    }
}