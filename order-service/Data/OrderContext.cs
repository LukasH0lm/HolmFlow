// order-service/Data/OrderContext.cs
using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data;

public class OrderContext : DbContext
{
    public OrderContext(DbContextOptions<OrderContext> options)
        : base(options) { }

    // This line tells C# that there should be a table called "Orders"
    public DbSet<Order> Orders { get; set; }
}
