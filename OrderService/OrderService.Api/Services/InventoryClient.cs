using System.Net.Http.Json;

namespace OrderService.Api.Services;

public interface IInventoryClient
{
    Task<int> GetStockAsync(int productId);
}

public class InventoryClient : IInventoryClient
{
    private readonly HttpClient _httpClient;

    public InventoryClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int> GetStockAsync(int productId)
    {
        var response = await _httpClient.GetAsync($"api/inventory/{productId}");

        if (!response.IsSuccessStatusCode)
        {
            return 0;
        }

        var result = await response.Content.ReadFromJsonAsync<InventoryResponse>();

        return result?.Stock ?? 0;
    }
}

public class InventoryResponse
{
    public int ProductId { get; set; }
    public int Stock { get; set; }
}