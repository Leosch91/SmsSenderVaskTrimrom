using System.Net.Http.Headers;
using System.Text;

public class SmsService
{
    private readonly HttpClient _httpClient;
    private readonly string _username;
    private readonly string _password;

    public SmsService(HttpClient httpClient, string username, string password)
    {
        _httpClient = httpClient;
        _username = username;
        _password = password;
    }

    public async Task<string> SendSmsAsync(string recipient, string message, bool dryRun = true)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.46elks.com/a1/sms");

        //auth
       request.Headers.Authorization =
        new AuthenticationHeaderValue("Basic", Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_username}:{_password}")
        )
    );

        var data = new Dictionary<string, string>
            {
                ["from"] = "Trimrom74",
                ["to"] = recipient,
                ["message"] = message
            
            };

        if (dryRun)
        {
            data["dryrun"] = "yes";
        }

        request.Content = new FormUrlEncodedContent(data);

        //sende
        using var response = await _httpClient.SendAsync(request);
        string result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {result}");
        }

        Console.WriteLine($"HTTP Status: {(int)response.StatusCode}");
        return result;

    }
    
}   
