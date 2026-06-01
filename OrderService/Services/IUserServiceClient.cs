namespace OrderService.Services;

public interface IUserServiceClient
{
    Task<bool> CheckUserExistence(Guid userId);
   
}