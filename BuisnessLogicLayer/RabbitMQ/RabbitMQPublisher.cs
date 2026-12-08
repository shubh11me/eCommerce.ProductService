using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BuisnessLogicLayer.RabbitMQ
{
    public class RabbitMQPublisher : IRabbitMQPublisher,IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private  IConnection connection;
        private  IChannel channel;
        public RabbitMQPublisher(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private async Task Init(CancellationToken ct = default)
        {
            string hostName = _configuration["RabbitMQ_HostName"]!;
            string userName = _configuration["RabbitMQ_UserName"]!;
            string password = _configuration["RabbitMQ_Password"]!;
            string port = _configuration["RabbitMQ_Port"]!;
            ConnectionFactory connectionFactory = new ConnectionFactory()
            {
                HostName = hostName,
                UserName = userName,
                Password = password,
                Port = Convert.ToInt32(port)
            };

            connection = await connectionFactory.CreateConnectionAsync(ct);
            channel = await connection.CreateChannelAsync(cancellationToken:ct);
        }
        public async Task Publish<T>(string routingKey, T message,CancellationToken ct=default)
        {
            await Init(ct);
            string messageJson = JsonSerializer.Serialize(message);
            byte[] messageBytes = Encoding.UTF8.GetBytes(messageJson);
            var exchangeName = _configuration["RabbitMQ_exchangeName"];
            await channel.ExchangeDeclareAsync(exchangeName, "direct", true,cancellationToken: ct);
            await channel.BasicPublishAsync(exchangeName, routingKey, messageBytes, ct);
        }

        public async ValueTask DisposeAsync()
        {
            await channel.CloseAsync();
            await connection.CloseAsync();
        }
    }
}
