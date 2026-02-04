using HttpLibrary;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        var services = new ServiceCollection();
        services.AddCustomHttpService();

        var provider = services.BuildServiceProvider();

        var httpService = provider.GetRequiredService<IHttpService>();
        var loggerService = provider.GetRequiredService<ILoggerService>();

        var json = await httpService.GetFromJsonAsync<JsonElement>("https://jsonplaceholder.typicode.com/posts/1");

        Console.WriteLine("Post ID: " + json.GetProperty("id").GetInt32());
        Console.WriteLine("Body: " + json.GetProperty("body").GetString());
        Console.WriteLine("Title: " + json.GetProperty("title").GetString());

        loggerService.Log("The information is complete");
    }
}

