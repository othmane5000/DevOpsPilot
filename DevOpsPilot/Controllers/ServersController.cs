using System.ComponentModel.DataAnnotations;
using DevOpsPilot.Api.Data;
using DevOpsPilot.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevOpsPilot.Api.Controllers;

public record CreateServerRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(45)] string IpAddress);

[ApiController]
[Route("api/servers")]
public class ServersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Servers.OrderBy(s => s.CreatedAtUtc).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateServerRequest request)
    {
        var server = new Server(Guid.NewGuid(), request.Name,
            request.IpAddress, DateTime.UtcNow);

        db.Servers.Add(server);
        await db.SaveChangesAsync();

        return Created($"/api/servers/{server.Id}", server);
    }
}