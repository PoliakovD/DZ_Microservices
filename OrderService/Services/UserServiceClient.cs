using System.Net;

namespace OrderService.Services;

public class UserServiceClient( HttpClient http, ILogger<UserServiceClient> logger):IUserServiceClient
{
    public async Task<bool> CheckUserExistence(Guid userId)
    {
        var path = $"/api/users/{userId}";
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        try
        { 
            var response = await http.SendAsync(request);

            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            return false;
        }
    }
    
}