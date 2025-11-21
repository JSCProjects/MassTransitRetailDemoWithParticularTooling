using NServiceBus;

namespace Messages
{
    public class OrderBilledEvent :
        IEvent
    {
        public string OrderId { get; set; }
    }
}