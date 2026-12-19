using System.Text.Json.Serialization;

namespace ModaStore.Models;

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string? ImageUrl { get; set; }

    [JsonIgnore]
    public int AvailableStock { get; set; }

    [JsonIgnore]
    public decimal LineTotal => UnitPrice * Quantity;
}