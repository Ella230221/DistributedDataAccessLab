using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using InventoryService.Api.Data;
using InventoryService.Api.Models;

namespace InventoryService.Api.Services;

public class RabbitMQConsumer
{
    private readonly IServiceProvider _serviceProvider;

    public RabbitMQConsumer(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void Start()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        };

        IConnection? connection = null;

        // ✅ 等待 RabbitMQ 启动
        while (connection == null)
        {
            try
            {
                connection = factory.CreateConnection();
            }
            catch
            {
                Console.WriteLine("⏳ Waiting for RabbitMQ...");
                Thread.Sleep(3000);
            }
        }

        var channel = connection.CreateModel();

        // ✅ 声明队列
        channel.QueueDeclare(
            queue: "orders-queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                Console.WriteLine($"📥 Received: {message}");

                var order = JsonSerializer.Deserialize<OrderMessage>(message);

                if (order == null)
                {
                    Console.WriteLine("❌ Invalid message");
                    channel.BasicAck(ea.DeliveryTag, false);
                    return;
                }

                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

                // 🔍 Debug: 当前数据库状态
                var all = db.InventoryItems.ToList();
                Console.WriteLine($"📊 DB COUNT: {all.Count}");
                foreach (var i in all)
                {
                    Console.WriteLine($"DB → ProductId:{i.ProductId}, Stock:{i.Stock}");
                }

                var item = db.InventoryItems
                    .FirstOrDefault(x => x.ProductId == order.ProductId);

                // ✅ A+：如果不存在自动创建库存
                if (item == null)
                {
                    Console.WriteLine("⚠️ Item not found → auto create");

                    item = new InventoryItem
                    {
                        ProductId = order.ProductId,
                        Stock = 100   // 默认库存（可改）
                    };

                    db.InventoryItems.Add(item);
                    db.SaveChanges();
                }

                // ❌ 库存不足
                if (item.Stock < order.Quantity)
                {
                    Console.WriteLine("❌ Not enough stock");
                    channel.BasicAck(ea.DeliveryTag, false);
                    return;
                }

                // ✅ 正确扣库存（核心）
                item.Stock -= order.Quantity;

                db.SaveChanges();

                Console.WriteLine(
                    $"✅ Stock updated → Product {order.ProductId}, -{order.Quantity}, Remaining: {item.Stock}"
                );

                // ✅ ACK（非常关键）
                channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");

                // ❗ 即使异常也 ACK，避免死循环（课堂项目推荐）
                channel.BasicAck(ea.DeliveryTag, false);
            }
        };

        // ✅ 手动 ACK 模式
        channel.BasicConsume(
            queue: "orders-queue",
            autoAck: false,
            consumer: consumer
        );

        Console.WriteLine("🚀 Inventory Consumer Started");
    }
}