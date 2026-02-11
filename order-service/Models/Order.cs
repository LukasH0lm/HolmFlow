// order-service/Models/Order.cs
namespace OrderService.Models;

public class Order
{
    public int Id { get; set; } // Primary Key
    public string Product { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "Created";
}
