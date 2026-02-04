namespace HttpLibrary
{
    using System;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Threading.Tasks;
    using Microsoft.Extensions.DependencyInjection;

    // Public interface exposes only what consumers need
    public interface IHttpService
    {
        Task<T> GetFromJsonAsync<T>(string url);
        Task<string> PostAsync(string url, string content);
    }

    // Internal implementation hides details
    internal class HttpService : IHttpService
    {
        private readonly HttpClient _httpClient;

        public HttpService(HttpClient httpClient = null)
        {
            _httpClient = httpClient ?? new HttpClient();
        }

        public async Task<T> GetFromJsonAsync<T>(string url)
        {
            return await ExecuteWithRetry(async () =>
            {
                var result = await _httpClient.GetFromJsonAsync<T>(url);
                if (result == null)
                {
                    throw new Exception("Received null response.");
                }
                return result;
            });
        }

        public async Task<string> PostAsync(string url, string content)
        {
            return await ExecuteWithRetry(async () =>
            {
                var response = await _httpClient.PostAsync(url, new StringContent(content));
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            });
        }

        // Hidden retry logic
        private async Task<T> ExecuteWithRetry<T>(Func<Task<T>> operation, int retries = 3)
        {
            for (int attempt = 1; attempt <= retries; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (Exception) when (attempt < retries)
                {
                    await Task.Delay(500 * attempt); // exponential backoff
                }
            }
            throw new Exception("Operation failed after retries.");
        }
    }

    // Factory to create instances safely
    public static class HttpServiceFactory
    {
        public static IHttpService Create()
        {
            return new HttpService();
        }
    }

    // Extension method for DI registration
    public static class HttpServiceExtensions
    {
        public static IServiceCollection AddCustomHttpService(this IServiceCollection services)
        {
            services.AddSingleton<IHttpService, HttpService>();
            return services;
        }
    }
}