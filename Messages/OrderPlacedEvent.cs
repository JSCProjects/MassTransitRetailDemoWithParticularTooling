using NServiceBus;

namespace Messages
{
    public class OrderPlacedEvent :
        IEvent
    {
        public string OrderId { get; set; }
    }
}