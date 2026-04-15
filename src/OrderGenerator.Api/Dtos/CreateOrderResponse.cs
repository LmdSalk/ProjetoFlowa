namespace OrderGenerator.Api.Dtos;

public class CreateOrderResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ClOrdId { get; set; }
    public string? Symbol { get; set; }
    public string? Side { get; set; }
    public decimal? Quantity { get; set; }
    public decimal? Price { get; set; }
}