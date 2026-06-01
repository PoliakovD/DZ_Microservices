using Shared.Models;

namespace UserService.DAL;

public interface IUsersRepository
{
    ValueTask AddUserAsync(User request);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<User?> GetUserByEmailAsync(string email);
    
    
}