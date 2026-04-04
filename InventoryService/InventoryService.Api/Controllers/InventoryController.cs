using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryService.Api.Data;
using InventoryService.Api.Models;

namespace InventoryService.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly InventoryDbContext _context;

    public InventoryController(InventoryDbContext context)
    {
        _context = context;
    }

    //  GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _context.InventoryItems.ToListAsync();

        var result = items.Select(i => new InventoryItemDto
        {
            ProductId = i.ProductId,
            Stock = i.Stock
        });

        return Ok(result);
    }

    //  GET BY PRODUCT ID
    [HttpGet("{productId}")]
    public async Task<IActionResult> GetStock(int productId)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (item == null)
            return NotFound();

        return Ok(new InventoryItemDto
        {
            ProductId = item.ProductId,
            Stock = item.Stock
        });
    }

    //  CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InventoryItemDto dto)
    {
        var exists = await _context.InventoryItems
            .AnyAsync(x => x.ProductId == dto.ProductId);

        if (exists)
            return BadRequest("Product already exists");

        var item = new InventoryItem
        {
            ProductId = dto.ProductId,
            Stock = dto.Stock
        };

        await _context.InventoryItems.AddAsync(item);
        await _context.SaveChangesAsync();

        return Ok(item);
    }

    //  UPDATE STOCK
    [HttpPut("{productId}")]
    public async Task<IActionResult> UpdateStock(int productId, [FromBody] int newStock)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (item == null)
            return NotFound();

        item.Stock = newStock;

        await _context.SaveChangesAsync();

        return Ok(item);
    }
}