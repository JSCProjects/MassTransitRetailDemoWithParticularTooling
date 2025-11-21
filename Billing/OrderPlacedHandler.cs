using System.Threading.Tasks;
using Messages;
using NServiceBus;
using Microsoft.Extensions.Logging;

namespace Billing
{
    public class OrderPlacedHandler (ILogger<OrderPlacedHandler> logger):
        IHandleMessages<OrderPlacedEvent>
    {

        public Task Handle(OrderPlacedEvent message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received OrderPlaced, OrderId = {OrderId} - Charging credit card...", message.OrderId);

            var orderBilled = new OrderBilledEvent
            {
                OrderId = message.OrderId
            };
            return context.Publish(orderBilled);
        }
    }
}