namespace OrderService.DTO;

public record CreateOrderRequest(Guid UserId, string ProductName, decimal Amount);