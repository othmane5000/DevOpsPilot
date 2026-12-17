using DevOpsPilot.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevOpsPilot.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Server> Servers => Set<Server>();
    public DbSet<MetricSample> Metrics => Set<MetricSample>();
    public DbSet<Incident> Incidents => Set<Incident>();
}
