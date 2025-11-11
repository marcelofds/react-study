namespace PokeApi.Client.Application.Clients;

public class PokeClient
{
    private HttpClient _httpClient;

    public PokeClient()
    {
        _httpClient = new HttpClient();
        
    }
    
}