using EstoqueApi.DTOs;
using EstoqueApi.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace EstoqueApi
{
    public class OrderCreatedConsumer
    {
        public static async Task AddOrderCreatedConsumer(Services.Products.IProductService productService)
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "pedido", durable: false, exclusive: false, autoDelete: false,
                arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var order = JsonSerializer.Deserialize<Order>(message);
                
                foreach (var item in order.Items)
                {
                    await productService.UpdateProductStockAsync(item.ProductId, item.Quantity);
                }
                Console.WriteLine($" [x] Received {message}");
                return;
            };

            await channel.BasicConsumeAsync("pedido", autoAck: true, consumer: consumer);

        }
    }
}
