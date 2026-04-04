namespace ApiGateway.Models;

public class Order
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public decimal Total { get; set; }
}