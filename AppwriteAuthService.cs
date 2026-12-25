using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BiboLite;

public class AppwriteAuthService
{
    private const string Endpoint = "https://fra.cloud.appwrite.io/v1";
    private const string ProjectId = "6b2e61770005c745f013";

    private static readonly HttpClient Client = new();

    public async Task<string?> RegisterAsync(
        string name, string email, string password)
    {
        var data = new
        {
            userId = Guid.NewGuid().ToString(),
            email,
            password,
            name
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post, $"{Endpoint}/account");

        request.Headers.Add("X-Appwrite-Project", ProjectId);
        request.Content = JsonContent.Create(data);

        using var response = await Client.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception(GetError(result));

        return await LoginAsync(email, password);
    }

    public async Task<string?> LoginAsync(
        string email, string password)
    {
        var data = new { email, password };

        using var request = new HttpRequestMessage(
            HttpMethod.Post, $"{Endpoint}/account/sessions/email");

        request.Headers.Add("X-Appwrite-Project", ProjectId);
        request.Content = JsonContent.Create(data);

        using var response = await Client.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception(GetError(result));

        using var document = JsonDocument.Parse(result);

        return document.RootElement
            .GetProperty("userId").GetString();
    }

    private static string GetError(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("message").GetString()
                   ?? "Authentication failed.";
        }
        catch
        {
            return "Authentication failed. Please try again.";
        }
    }
}
