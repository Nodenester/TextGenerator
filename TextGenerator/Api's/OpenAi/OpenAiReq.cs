using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using TextGenerator.Api_s.OpenAi.Data;

namespace TextGenerator.Api_s.OpenAi
{
    public class OpenAiReq
    {
        public async Task<CurieResponse> ReqTextCurie(string inptext)
        {
            // In production code, don't destroy the HttpClient through using, but better use IHttpClientFactory factory or at least reuse an existing HttpClient instance
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("POST"), "https://api.openai.com/v1/completions"))
                {
                    request.Headers.TryAddWithoutValidation("Authorization", "Bearer YOUR_OPENAI_API_KEY");

                    request.Content = new StringContent("{\n  \"model\": \"curie\",\n  \"prompt\": \"" + inptext + "\",\n \"max_tokens\": 20,\n  \"temperature\": 0.7\n}");
                    request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");

                    var response = await httpClient.SendAsync(request);
                    string jsonstring = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CurieResponse>(jsonstring);

                }
            }
        }
    }
}
