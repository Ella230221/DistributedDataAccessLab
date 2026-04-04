namespace OrderService.Api.Models;

public class StockUpdatedMessage
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}