using Shared.Models;
using UserService.DTO;

namespace UserService.Services;

public interface IUserService
{
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetUserByIdAsync(Guid id);
    ValueTask<string> AdduserAsync(CreateUserRequest request);
    Task<IEnumerable<User>> GetAllUsersAsync();
}