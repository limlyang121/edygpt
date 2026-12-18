using EdyGpt.Options;
using Microsoft.Extensions.Options;

namespace EdyGpt.Services
{
    public class GeminiChatService : IChatService
    {
        private readonly HttpClient _httpClient;
        private readonly GeminiOptions _options;
        private readonly ILogger<GeminiChatService> _logger;

        public GeminiChatService(HttpClient httpClient, IOptions<GeminiOptions> options, ILogger<GeminiChatService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<string?> GetReplyAsync(string message, CancellationToken cancellationToken = default)
        {
            GeminiPart part = new(message);
            GeminiContent content = new("user", new List<GeminiPart> { part });
            // Create the request for the google API, which is a list of messages. We only send one message, the user's message.
            GeminiRequest request = new (new List<GeminiContent> { content });

            string url = $"models/{_options.Model}:generateContent";
            //Call the API (the google gemini api)
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Gemini API request failed with status code {StatusCode}: {Error}", response.StatusCode, error);
                return null;
            }
            //The response is a GeminiResponse, which contains a list of candidates. We only use the first candidate, which is the default.
            GeminiResponse? body = await response.Content.ReadFromJsonAsync<GeminiResponse>(cancellationToken: cancellationToken);
            return GetText(body);
        }

        private static string? GetText(GeminiResponse? body)
        {
            if (body == null || body.Candidates == null || body.Candidates.Count == 0)
            {
                return null;
            }
            GeminiContent? content = body.Candidates[0].Content;
            if (content == null || content.Parts == null || content.Parts.Count == 0)
            {
                return null;
            }

            string text = "";
            foreach(GeminiPart part in content.Parts)
            {
                if (!string.IsNullOrEmpty(part.Text))
                {
                    text += part.Text;
                }
            }
            if (text.Length == 0)
            {
                return null;
            }
            return text;
        }
    }
}
