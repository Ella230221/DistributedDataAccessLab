namespace InventoryService.Api.Models;

using System.Text.Json.Serialization;

public class OrderMessage
{
    [JsonPropertyName("productId")]
    public int ProductId { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
}