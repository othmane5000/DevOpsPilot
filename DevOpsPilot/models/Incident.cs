namespace DevOpsPilot.Api.Models;

public record Incident(Guid Id, Guid ServerId, string Title,
    string Status, DateTime CreatedAtUtc);