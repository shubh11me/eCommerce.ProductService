namespace BuisnessLogicLayer.RabbitMQ
{
    public interface IRabbitMQPublisher
    {
        Task Publish<T>(string routingKey, T message, CancellationToken ct = default);
    }
}
