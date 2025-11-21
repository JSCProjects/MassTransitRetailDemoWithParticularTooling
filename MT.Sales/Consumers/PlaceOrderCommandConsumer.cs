using MassTransit;
using Messages;
using Microsoft.Extensions.Logging;

namespace MT.Sales.Consumers;

public class PlaceOrderCommandConsumer(ILogger<PlaceOrderCommandConsumer> logger) : IConsumer<PlaceOrderCommand>
{
    public Task Consume(ConsumeContext<PlaceOrderCommand> context)
    {
        logger.LogInformation("Received PlaceOrder, OrderId = {OrderId}", context.Message.OrderId);
        
        var orderPlaced = new OrderPlacedEvent
        {
            OrderId = context.Message.OrderId
        };
        return context.Publish(orderPlaced);
    }
}