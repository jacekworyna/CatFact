using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;

var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
services.AddHttpClient();
services.AddTransient<CatService>();

var provider = services.BuildServiceProvider();

var myService = provider.GetRequiredService<CatService>();
await myService.GetAndSaveFactAsync();


class CatService
{
    private readonly HttpClient _httpClient;

    public CatService(HttpClient http)
    {
        _httpClient = http;
    }

    public async Task GetAndSaveFactAsync()
    {
        var fact = await _httpClient.GetFromJsonAsync<CatFact>("https://catfact.ninja/fact");
        Console.WriteLine(fact?.Fact);
        File.AppendAllText("catfacts.txt", fact?.Fact + Environment.NewLine);
    }
}

class CatFact
{
    public string Fact { get; set; }
    public int Length { get; set; }
    public CatFact(string fact, int length)
    {
        Fact = fact;
        Length = length;
    }
}
