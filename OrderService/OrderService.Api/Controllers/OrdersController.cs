using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Models;
using OrderService.Api.Services;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _context;
    private readonly ICustomerClient _customerClient;
    private readonly IProductClient _productClient;

    public OrdersController(
        OrdersDbContext context,
        ICustomerClient customerClient,
        IProductClient productClient)
    {
        _context = context;
        _customerClient = customerClient;
        _productClient = productClient;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _context.Orders.ToListAsync();
        return Ok(orders);
    }

    // POST: api/orders
    [HttpPost]
    public async Task<IActionResult> Create(Order order)
    {
        // 1️⃣ Validate customer
        var customerExists =
            await _customerClient.CustomerExistsAsync(order.CustomerId);

        if (!customerExists)
            return BadRequest("Customer does not exist.");

        // 2️⃣ Validate product
        var productExists =
            await _productClient.ProductExistsAsync(order.ProductId);

        if (!productExists)
            return BadRequest("Product does not exist.");

        // 3️⃣ Create order
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        return Ok(order);
    }
}