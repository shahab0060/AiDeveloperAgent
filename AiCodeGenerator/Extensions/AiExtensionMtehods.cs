using static System.Net.WebRequestMethods;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

namespace AiCodeGenerator.Extensions
{
    public static class AiExtensionMethods
    {
        private static string _apiKey = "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";
        private static HttpClient _http = new HttpClient();
        public async static Task<string> CallOpenAi(this string prompt)
        {
            var payload = new
            {
                model = "gpt-4o",
                messages = new[]
         {
         new { role = "user", content = prompt }
     }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString().ExtractJsonFromCodeBlock();

        }
    }
}
