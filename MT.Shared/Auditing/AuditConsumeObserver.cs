using System.Reflection;
using Azure.Messaging.ServiceBus;
using MassTransit;
using Newtonsoft.Json;

namespace MT.Shared.Auditing;

public class AuditConsumeObserver(string connectionString) : IConsumeObserver
{
    private const string NServiceBusDateTimeFormat = "yyyy-MM-dd HH:mm:ss:ffffff Z";
    private DateTime _startTime;
    private readonly string _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public Task PreConsume<T>(ConsumeContext<T> context) where T : class
    {
        _startTime = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task PostConsume<T>(ConsumeContext<T> context) where T : class
    {
        return Task.Run(async () =>
        {
            try
            {
                await using var client = new ServiceBusClient(_connectionString);

                var sender = client.CreateSender("audit");

                var correlationId = context.CorrelationId ?? context.MessageId;

                var body = JsonConvert.SerializeObject(context.Message);
                var message = new ServiceBusMessage(body)
                {
                    ContentType = "application/json",
                    CorrelationId = correlationId?.ToString("D"),
                    ReplyTo = context.Host.ProcessName,
                };
                message.ApplicationProperties[NsbHeaders.ContentType] = message.ContentType;
                message.ApplicationProperties[NsbHeaders.ConversationId] = context.ConversationId?.ToString("D");
                message.ApplicationProperties[NsbHeaders.CorrelationId] = correlationId?.ToString("D");
                message.ApplicationProperties[NsbHeaders.EnclosedMessageTypes] = typeof(T).AssemblyQualifiedName;
                message.ApplicationProperties[NsbHeaders.MessageId] = context.MessageId?.ToString("D");
                message.ApplicationProperties[NsbHeaders.MessageIntent] =
                    typeof(T).Name.EndsWith("Command") ? "Send" : "Publish";
                message.ApplicationProperties[NsbHeaders.OriginatingEndpoint] = context.Host.ProcessName;
                message.ApplicationProperties[NsbHeaders.OriginatingMachine] = context.Host.MachineName;

                message.ApplicationProperties[NsbHeaders.ProcessingEnded] =
                    DateTime.UtcNow.ToString(NServiceBusDateTimeFormat);
                message.ApplicationProperties[NsbHeaders.ProcessingEndpoint] =
                    Assembly.GetEntryAssembly().GetName().Name;
                message.ApplicationProperties[NsbHeaders.ProcessingMachine] = Environment.MachineName;
                message.ApplicationProperties[NsbHeaders.ProcessingStarted] =
                    _startTime.ToString(NServiceBusDateTimeFormat);
                message.ApplicationProperties[NsbHeaders.ReplyToAddress] = context.Host.ProcessName;
                message.ApplicationProperties[NsbHeaders.TimeSent] =
                    context.SentTime!.Value.ToString(NServiceBusDateTimeFormat);

                message.ApplicationProperties[NsbHeaders.OriginatingHostId] = DeterministicGuid
                    .Create(context.Host.ProcessName, context.Host.MachineName).ToString("N");
                message.ApplicationProperties[NsbHeaders.HostId] =
                    DeterministicGuid.Create(typeof(T).Name, Environment.MachineName).ToString("N");
                message.ApplicationProperties[NsbHeaders.HostDisplayName] = Environment.MachineName;

                message.ApplicationProperties[NsbHeaders.NServiceBusVersion] = "9.2.7";

                if (context.MessageId != correlationId)
                {
                    message.ApplicationProperties[NsbHeaders.RelatedTo] = correlationId?.ToString("D");
                }

                await sender.SendMessageAsync(message);
            }
            catch
            {
                // Don't let this stop the message from being consumed
            }
        });
    }

    public Task ConsumeFault<T>(ConsumeContext<T> context, Exception exception) where T : class
        => Task.CompletedTask;
}