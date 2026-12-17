using System.ComponentModel.DataAnnotations;
using DevOpsPilot.Api.Data;
using DevOpsPilot.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevOpsPilot.Api.Controllers;

public record MetricRequest(Guid ServerId,
    [Range(0, 100)] double MemoryPercent,
    [Range(0, 100)] double DiskPercent);

[ApiController]
[Route("api/agent/metrics")]
public class MetricsController(AppDbContext db) : ControllerBase
{
    private const double MemoryThreshold = 90;

    [HttpPost]
    public async Task<IActionResult> Create(MetricRequest r)
    {
        if (!await db.Servers.AnyAsync(s => s.Id == r.ServerId))
            return NotFound("Serveur inconnu");

        db.Metrics.Add(new MetricSample(Guid.NewGuid(), r.ServerId,
            r.MemoryPercent, r.DiskPercent, DateTime.UtcNow));

        if (r.MemoryPercent > MemoryThreshold && !await db.Incidents.AnyAsync(
                i => i.ServerId == r.ServerId && i.Status == "Open"))
        {
            db.Incidents.Add(new Incident(Guid.NewGuid(), r.ServerId,
                $"Mémoire élevée : {r.MemoryPercent:F0} %", "Open", DateTime.UtcNow));
        }

        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("latest")]
    public async Task<IActionResult> Latest()
    {
        var m = await db.Metrics.OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync();
        return m is null ? NoContent() : Ok(m);
    }
}