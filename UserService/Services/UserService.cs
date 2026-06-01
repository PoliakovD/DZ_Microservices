using Shared.Models;
using UserService.DAL;
using UserService.DTO;

namespace UserService.Services;

public class UserService(IUsersRepository repository) : IUserService
{
    

    public async Task<User?> GetUserByEmailAsync(string email) =>
        await repository.GetUserByEmailAsync(email);


    public async Task<User?> GetUserByIdAsync(Guid id) =>
        await repository.GetUserByIdAsync(id);

    public async ValueTask<string> AdduserAsync(CreateUserRequest request)
    {
        var user = new User()
        {
            Username = request.Username,
            Email = request.Email
        };
        try
        {
            await repository.AddUserAsync(user);
            return user.Id.ToString();
        }
        catch
        {
            return "Unable to add User";
        }
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync() =>
         await repository.GetAllUsersAsync();
}