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

    [HttpGet("{productId}")]
    public async Task<IActionResult> GetStock(int productId)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        await _context.InventoryItems.AddAsync(item);
        await _context.SaveChangesAsync();

        return Ok(item);
    }

    [HttpPut("{productId}")]
    public async Task<IActionResult> UpdateStock(int productId, int newStock)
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