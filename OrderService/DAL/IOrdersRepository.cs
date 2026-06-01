
using OrderService.Models;

namespace OrderService.DAL;

public interface IOrdersRepository
{
    ValueTask AddOrderAsync(Order request);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order?> GetOrderByIdAsync(Guid orderId);
  
    
    
}