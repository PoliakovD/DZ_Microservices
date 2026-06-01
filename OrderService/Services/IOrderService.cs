using OrderService.DTO;
using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    Task CreateOrderAsync(CreateOrderRequest request);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
}