using Microsoft.AspNetCore.Mvc;
using OrderGenerator.Api.Dtos;
using OrderGenerator.Api.Services;

namespace OrderGenerator.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var response = await _orderService.CreateOrderAsync(request);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }
}