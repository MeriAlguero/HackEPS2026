
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TeachAI.Data;
using TeachAI.Components.Data.Models;

namespace TeachAI.Services
{
    public class ChatService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ChatService(
            ApplicationDbContext db,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<string> SendMessageAsync(int studentId, string message)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("OpenAI API key is not configured.");

            var history = await _db.ChatMessages
                .Where(m => m.StudentId == studentId)
                .OrderByDescending(m => m.CreatedAt)
                .ThenByDescending(m => m.Id)
                .Take(10)
                .ToListAsync();

            history.Reverse();

            var input = new List<object>
            {
                new
                {
                    role = "system",
                    content = "You are TechAI, a friendly programming tutor for beginner students. Help students understand Python through explanations, questions and hints. Do not simply give away answers immediately. Encourage them to reason step by step. Use clear, simple language."
                }
            };

            foreach (var oldMessage in history)
            {
                input.Add(new
                {
                    role = oldMessage.IsFromStudent ? "user" : "assistant",
                    content = oldMessage.Message
                });
            }

            _db.ChatMessages.Add(new ChatMessage
            {
                StudentId = studentId,
                Message = message,
                IsFromStudent = true,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            input.Add(new
            {
                role = "user",
                content = message
            });

            var client = _httpClientFactory.CreateClient();

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.openai.com/v1/responses");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            request.Content = JsonContent.Create(new
            {
                model = "gpt-4.1-mini",
                input
            });

            using var response = await client.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"OpenAI error ({(int)response.StatusCode}): {responseText}");
            }

            using var document = JsonDocument.Parse(responseText);

            string answer = "";

            foreach (var output in document.RootElement
                         .GetProperty("output").EnumerateArray())
            {
                if (!output.TryGetProperty("content", out var content))
                    continue;

                foreach (var item in content.EnumerateArray())
                {
                    if (item.TryGetProperty("type", out var type) &&
                        type.GetString() == "output_text")
                    {
                        answer += item.GetProperty("text").GetString();
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(answer))
                answer = "I couldn't generate an answer. Please try again.";

            _db.ChatMessages.Add(new ChatMessage
            {
                StudentId = studentId,
                Message = answer,
                IsFromStudent = false,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            return answer;
        }
    }
}
