using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using OrderService.Api.Models;

namespace OrderService.Api.Services;

public class RabbitMQPublisher
{
    public void PublishOrder(Order order)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "orders-queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );


        var message = JsonSerializer.Serialize(new
        {
            productId = order.ProductId,
            quantity = order.Quantity
        });

        Console.WriteLine(" Sent message: " + message);

        var body = Encoding.UTF8.GetBytes(message);

        channel.BasicPublish(
            exchange: "",
            routingKey: "orders-queue",
            body: body
        );
    }
}