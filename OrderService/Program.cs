using OrderService.DAL;
using OrderService.DTO;
using OrderService.Services;

namespace OrderService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        
        builder.Services.AddDbContext<OrdersDbContext>();
        builder.Services.AddScoped<IOrdersRepository, OrdersRepository>();
        builder.Services.AddScoped<IOrderService, Services.OrderService>();

        builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(c =>
        {
            var baseUrl = builder.Configuration["UserService:BaseUrl"]
                          ?? throw new InvalidOperationException("UserService:BaseUrl is not configured");
            c.BaseAddress = new Uri(baseUrl);
        });
      

        
        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
            db.Database.EnsureCreated();
        }

        app.MapPost("/api/orders", async (CreateOrderRequest request,IOrderService service) =>
        {
            try
            {
                await service.CreateOrderAsync(request);
                return Results.Ok();
            }
            catch
            {
                return Results.BadRequest();
            }
        });
        app.MapGet("/api/orders", async (IOrderService service) =>
        {
            try
            {
                return Results.Ok(await service.GetAllOrdersAsync());
            }
            catch
            {
                return Results.BadRequest();
            }
        });
            

        app.Run();
    }
}