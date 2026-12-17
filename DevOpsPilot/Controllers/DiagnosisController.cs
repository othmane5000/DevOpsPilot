using System.Text.Json;
using DevOpsPilot.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevOpsPilot.Api.Controllers;

[ApiController]
[Route("api/incidents/{id:guid}/diagnosis")]
public class DiagnosisController(AppDbContext db, IHttpClientFactory factory,
    IConfiguration config) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(Guid id)
    {
        var incident = await db.Incidents.FindAsync(id);
        if (incident is null) return NotFound();

        var key = config["Gemini:ApiKey"];
        if (string.IsNullOrEmpty(key))
            return StatusCode(500, new { error = "Clé Gemini manquante" });

        var metrics = await db.Metrics.Where(m => m.ServerId == incident.ServerId)
            .OrderByDescending(m => m.CreatedAtUtc).Take(10).ToListAsync();
        var data = string.Join("\n", metrics.Select(m =>
            $"mémoire {m.MemoryPercent:F0} %, disque {m.DiskPercent:F0} %"));

        var prompt = $"Tu es un assistant DevOps. Réponds en français, en 6 lignes " +
            "maximum, sans Markdown : causes possibles et vérifications sous Windows.\n" +
            $"Incident : {incident.Title}\nMesures :\n{data}";

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");
            request.Headers.Add("x-goog-api-key", key.Trim());
            request.Content = JsonContent.Create(new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } }
            });

            using var response = await factory.CreateClient().SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return StatusCode(502, new { error = $"Google : {(int)response.StatusCode}" });

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var parts = json.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts");
            var text = string.Concat(parts.EnumerateArray()
                .Select(p => p.TryGetProperty("text", out var t) ? t.GetString() : ""));

            return Ok(new { diagnosis = text });
        }
        catch (Exception ex)
        {
            return StatusCode(502, new { error = $"{ex.GetType().Name} : {ex.Message}" });
        }
    }
}