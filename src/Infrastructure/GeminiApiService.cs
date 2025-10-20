using Application.Events;
using Domain;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Gemini
{
    public class GeminiApiService : IGeminiApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _geminiApiKey;
        private readonly string _geminiEndpoint;

        public GeminiApiService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _geminiApiKey = configuration["Gemini:ApiKey"]!;
            _geminiEndpoint = configuration["Gemini:Endpoint"]!;
        }

        public async Task<string> GuessCityAsync(Event ev)
        {
            var prompt = $"Titolo evento:{ev.Titolo}, Descrizione link:{ev.LinkTitolo}, URL img:{ev.LinkImg}. URL sito:{ev.LinkTitolo}";

            var requestBody = JsonSerializer.Serialize(new
            {
                prompt = $"In quale città si svolge l'evento? {prompt} Rispondi solo con la città."
            });

            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_geminiApiKey}");

            var response = await _httpClient.PostAsync(_geminiEndpoint, content);
            var json = await response.Content.ReadAsStringAsync();

            // custom parsing: dipende da struttura risposta Gemini!
            var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("completion").GetString()!;
        }
    }
}
