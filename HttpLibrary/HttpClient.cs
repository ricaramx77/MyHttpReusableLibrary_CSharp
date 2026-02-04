namespace HttpLibrary
{
    using System;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Threading.Tasks;
    using Microsoft.Extensions.DependencyInjection;

    public interface IHttpService
    {
        Task<T> GetFromJsonAsync<T>(string url);
        Task<string> PostAsync(string url, string content);
    }

    internal class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;
        private readonly ILoggerService _logger;

        public HttpService(HttpClient httpClient = null, ILoggerService logger = null)
        {
            _httpClient = httpClient ?? new HttpClient();
            _logger = logger ?? new LoggerService();
        }

        public async Task<T> GetFromJsonAsync<T>(string url)
        {
            _logger.Log("Starting GET request to " + url);

            return await ExecuteWithRetry(async () =>
            {
                var result = await _httpClient.GetFromJsonAsync<T>(url);
                if (result == null)
                {
                    throw new Exception("Received null response.");
                }
                _logger.Log("GET request successful.");
                return result;
            });
        }

        public async Task<string> PostAsync(string url, string content)
        {
            _logger.Log("Starting POST request to " + url);

            return await ExecuteWithRetry(async () =>
            {
                var response = await _httpClient.PostAsync(url, new StringContent(content));
                response.EnsureSuccessStatusCode();
                _logger.Log("POST request successful.");
                return await response.Content.ReadAsStringAsync();
            });
        }
                private async Task<T> ExecuteWithRetry<T>(Func<Task<T>> operation, int retries = 3)
        {
            for (int attempt = 1; attempt <= retries; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (Exception ex) when (attempt < retries)
                {
                    _logger.Log("Attempt " + attempt + " failed: " + ex.Message);
                    await Task.Delay(500 * attempt); 
                }
            }
            throw new Exception("Operation failed after retries.");
        }
    }
    public interface ILoggerService
    {
        void Log(string message);
    }
    internal class LoggerService : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine("[LOG] " + message);
        }
    }
    public static class HttpServiceFactory
    {
        public static IHttpService Create()
        {
            return new HttpService();
        }
    }
    public static class HttpServiceExtensions
    {
        public static IServiceCollection AddCustomHttpService(this IServiceCollection services)
        {
            services.AddSingleton<IHttpService, HttpService>();
            services.AddSingleton<ILoggerService, LoggerService>();
            return services;
        }
    }
}