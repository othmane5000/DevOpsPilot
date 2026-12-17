using DevOpsPilot.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevOpsPilot.Api.Controllers;

[ApiController]
[Route("api/incidents")]
public class IncidentsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Incidents.OrderByDescending(i => i.CreatedAtUtc).ToListAsync());

    [HttpPost("{id:guid}/resolve")]
    public async Task<IActionResult> Resolve(Guid id)
    {
        var count = await db.Incidents.Where(i => i.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, "Resolved"));
        return count == 0 ? NotFound() : NoContent();
    }
}