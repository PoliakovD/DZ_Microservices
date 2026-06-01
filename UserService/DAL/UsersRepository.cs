using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace UserService.DAL;

public class UsersRepository(UsersDbContext context) : IUsersRepository
{
    public async ValueTask AddUserAsync(User request) 
    {
        await context.Users.AddAsync(request);
        await context.SaveChangesAsync();
    }
       
    
    public async Task<IEnumerable<User>> GetAllUsersAsync() =>
        await context.Users.ToArrayAsync();

    public async Task<User?> GetUserByIdAsync(Guid userId) =>
        await context.Users.FirstOrDefaultAsync(o => o.Id == userId);

  

    public async Task<User?> GetUserByEmailAsync(string email) =>
        await context.Users.FirstOrDefaultAsync(o => o.Email == email);
    
}