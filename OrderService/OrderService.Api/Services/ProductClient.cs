using System.Net;

namespace OrderService.Api.Services;

public class ProductClient : IProductClient
{
    private readonly HttpClient _httpClient;

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        var response = await _httpClient
            .GetAsync($"/api/products/{productId}");   // 🔥 必须加 /

        return response.IsSuccessStatusCode;          // 🔥 更标准
    }
}