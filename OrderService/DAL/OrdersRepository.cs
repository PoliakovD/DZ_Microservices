using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.DAL;

public class OrdersRepository(OrdersDbContext context) : IOrdersRepository
{
    public async ValueTask AddOrderAsync(Order request) 
    {
        await context.Orders.AddAsync(request);
        await context.SaveChangesAsync();
    }
        
    
    public async Task<IEnumerable<Order>> GetAllOrdersAsync() =>
        await context.Orders.ToArrayAsync();

    public async Task<Order?> GetOrderByIdAsync(Guid orderId) =>
        await context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
    
}