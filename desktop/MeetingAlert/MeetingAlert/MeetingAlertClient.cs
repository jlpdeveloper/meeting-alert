using System.Net.Http.Json;

namespace MeetingAlert;

public class MeetingAlertClient : IDisposable
{
    private readonly HttpClient httpClient;
    private readonly string baseUrl;

    public MeetingAlertClient(string baseUrl = "http://meetings-alert.local:8080/color")
    {
        this.baseUrl = baseUrl;
        httpClient = new HttpClient();
    }

    public async Task SetColorAsync(string color)
    {
        try
        {
            Console.WriteLine($"Setting color to {color}");
            var response = await httpClient.PostAsJsonAsync(baseUrl, new { color });
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting color: {ex.Message}");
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
            Console.WriteLine($"Error getting color: {ex.Message}");
            return null;
        }
    }

    public void Dispose()
    {
        httpClient.Dispose();
        GC.SuppressFinalize(this);
    }

    private class ColorResponse
    {
        public string? Color { get; set; }
    }
}
