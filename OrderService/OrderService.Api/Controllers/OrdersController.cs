using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Models;
using OrderService.Api.Services;
using System.Text.Json;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _context;
    private readonly ICustomerClient _customerClient;
    private readonly IProductClient _productClient;
    private readonly IInventoryClient _inventoryClient;
    private readonly RabbitMQPublisher _publisher;

    public OrdersController(
        OrdersDbContext context,
        ICustomerClient customerClient,
        IProductClient productClient,
        IInventoryClient inventoryClient)
    {
        _context = context;
        _customerClient = customerClient;
        _productClient = productClient;
        _inventoryClient = inventoryClient;
        _publisher = new RabbitMQPublisher();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _context.Orders.ToListAsync();
        return Ok(orders);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        // 1️Check Customer
        var customerExists = await _customerClient.CustomerExistsAsync(dto.CustomerId);
        if (!customerExists)
            return BadRequest("Customer not found");

        // 2️ Check Product
        var productExists = await _productClient.ProductExistsAsync(dto.ProductId);
        if (!productExists)
            return BadRequest("Product not found");

        // 3️ Check Inventory
        var stock = await _inventoryClient.GetStockAsync(dto.ProductId);
        if (stock < dto.Quantity)
            return BadRequest("Out of stock");

        // 4️ Create Order
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            Total = dto.Total
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        // 5️ Publish to RabbitMQ
        _publisher.PublishOrder(order);

        return Ok(order);
    }
}