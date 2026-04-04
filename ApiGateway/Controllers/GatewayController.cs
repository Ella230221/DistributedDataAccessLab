using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ApiGateway.Models;

namespace ApiGateway.Controllers;

[ApiController]
[Route("gateway/orders")]
public class GatewayController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public GatewayController()
    {
        _httpClient = new HttpClient();
    }

    // 🔥 POST → OrderService
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order order)
    {
        var json = JsonSerializer.Serialize(order);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            "http://orderservice:8080/api/orders",
            content
        );

        var result = await response.Content.ReadAsStringAsync();

        return Ok(result);
    }

    // 🔥 GET → test
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Gateway is working");
    }
}