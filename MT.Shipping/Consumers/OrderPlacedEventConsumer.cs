using MassTransit;
using Messages;
using Microsoft.Extensions.Logging;

namespace MT.Shipping.Consumers
{
    public class OrderPlacedEventConsumer(ILogger<OrderPlacedEventConsumer> logger) :
        IConsumer<OrderPlacedEvent>
    {
        public Task Consume(ConsumeContext<OrderPlacedEvent> context)
        {
            logger.LogInformation("Received OrderPlaced, OrderId = {OrderId} - Should we ship now?", context.Message.OrderId);
            return Task.CompletedTask;
        }
    }
}