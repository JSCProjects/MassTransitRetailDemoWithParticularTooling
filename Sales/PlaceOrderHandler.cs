using System.Threading.Tasks;
using Messages;
using NServiceBus;
using Microsoft.Extensions.Logging;

#pragma warning disable 162

namespace Sales
{
    public class PlaceOrderHandler (ILogger<PlaceOrderHandler> logger) :
        IHandleMessages<PlaceOrderCommand>
    {

        public Task Handle(PlaceOrderCommand message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received PlaceOrder, OrderId = {OrderId}", message.OrderId);

            // This is normally where some business logic would occur

            // Uncomment to test throwing a systemic exception
            //throw new Exception("BOOM");

            var orderPlaced = new OrderPlacedEvent
            {
                OrderId = message.OrderId
            };
            return context.Publish(orderPlaced);
        }
    }
}

#pragma warning restore 162
