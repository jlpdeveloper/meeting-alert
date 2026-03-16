using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MeetingAlert;

public class MeetingAlertClient : IDisposable
{
    private readonly HttpClient httpClient;
    private readonly string baseUrl;
    private readonly bool disposeHttpClient;

    public MeetingAlertClient(string baseUrl = "http://meetings-alert.local:8080/color")
    {
        this.baseUrl = baseUrl;
        httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.ExpectContinue = false;
        httpClient.DefaultRequestHeaders.ConnectionClose = true;
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MeetingAlert/1.0");
        httpClient.DefaultRequestVersion = System.Net.HttpVersion.Version11;
        httpClient.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
        disposeHttpClient = true;
    }

    public MeetingAlertClient(HttpClient httpClient, string baseUrl = "http://meetings-alert.local:8080/color")
    {
        this.httpClient = httpClient;
        this.baseUrl = baseUrl;
        disposeHttpClient = false;
    }

    public async Task SetColorAsync(string color)
    {
        try
        {
            Console.WriteLine($"Setting color to {color}");
            var json = JsonSerializer.Serialize(new { color });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            // Some servers don't like charset=utf-8, let's remove it
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl)
            {
                Content = content,
                Version = System.Net.HttpVersion.Version10
            };

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting color: {ex}");
        }
    }

    public async Task<string?> GetColorAsync()
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<ColorResponse>(baseUrl);
            return response?.Color;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting color: {ex}");
            return null;
        }
    }

    public void Dispose()
    {
        if (disposeHttpClient)
        {
            httpClient.Dispose();
        }
        GC.SuppressFinalize(this);
    }

    private class ColorResponse
    {
        public string? Color { get; set; }
    }
}
