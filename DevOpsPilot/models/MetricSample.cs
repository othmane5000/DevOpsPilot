namespace DevOpsPilot.Api.Models;

public record MetricSample(Guid Id, Guid ServerId, double MemoryPercent,
    double DiskPercent, DateTime CreatedAtUtc);