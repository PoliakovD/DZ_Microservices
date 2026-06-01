using OrderService.DAL;
using OrderService.DTO;
using OrderService.Models;

namespace OrderService.Services;

public class OrderService(IOrdersRepository repository, IUserServiceClient client) : IOrderService
{
    public async Task CreateOrderAsync(CreateOrderRequest request)
    {
        var userExists = await client.CheckUserExistence(request.UserId);
        if (!userExists) throw new Exception("User not found");
        var order = new Order
        {
            UserId = request.UserId,
            ProductName = request.ProductName,
            Amount = request.Amount,
        };
        await repository.AddOrderAsync(order);
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync() =>
        await repository.GetAllOrdersAsync();
}