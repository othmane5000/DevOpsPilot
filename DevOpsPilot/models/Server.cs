namespace DevOpsPilot.Api.Models;

public record Server(Guid Id, string Name, string IpAddress, DateTime CreatedAtUtc);