namespace OrderService.Models;

public class Order
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    public required Guid UserId { get; set; }
    public string ProductName { get; set; }
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    
}