using Microsoft.AspNetCore.Http.HttpResults;
using UserService.DAL;
using UserService.DTO;
using UserService.Services;

namespace UserService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<UsersDbContext>();
        builder.Services.AddScoped<IUsersRepository, UsersRepository>();
        builder.Services.AddScoped<IUserService, Services.UserService>();
      
        
        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
            db.Database.EnsureCreated();
        }


        app.MapPost("/api/users", async (CreateUserRequest request,IUserService service) => 
        {
            try
            {
                var id = await service.AdduserAsync(request);
                return Results.Ok($"User was successfully added {id}");
            }
            catch
            {
                return Results.BadRequest();
            }
        });
        
        app.MapGet("/api/users",async (IUserService service) => 
            Results.Ok(await service.GetAllUsersAsync()));
        
        app.MapGet("/api/users/{id:guid}",async (Guid id, IUserService service) =>
        {
            var user = await service.GetUserByIdAsync(id);
            return user != null ? Results.Ok(await service.GetUserByIdAsync(id)) : Results.NotFound();
        });

        

        app.Run();
    }
}