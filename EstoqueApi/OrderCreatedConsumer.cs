using EstoqueApi.DTOs;
using EstoqueApi.Models;
using Microsoft.AspNetCore.Identity.Data;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Net.Http;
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

                string token;
                try
                {
                    token = await GetApiTokenAsync(); // chama o método que pega o token
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro ao autenticar na API de Vendas: {ex.Message}");
                    return;
                }
                var updateStatus = new { Status = "Confirmado" };
                var content = new StringContent(JsonSerializer.Serialize(updateStatus), Encoding.UTF8, "application/json");

                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await httpClient.PostAsync($"http://localhost:5174/{order.Id}/status", content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"✅ Pedido {order.Id} confirmado na VendasApi.");
                }
                else
                {
                    Console.WriteLine($"❌ Falha ao atualizar pedido {order.Id} na VendasApi.");
                }

                return;
            };

            await channel.BasicConsumeAsync("pedido", autoAck: true, consumer: consumer);

        }
        public static async Task<string> GetApiTokenAsync()
        {
            using var httpClient = new HttpClient();

            var loginRequest = new LoginRequest
            {
                Email = "admin@teste.com",
                Password = "123"
            };

            var response = await httpClient.PostAsJsonAsync("https://localhost:7177/login", loginRequest);
            response.EnsureSuccessStatusCode();

            var loginResponse = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Token))
            {
                throw new Exception("Não foi possível obter o token da API de Vendas");
            }

            return loginResponse.Token;
        }
        
    }
}
