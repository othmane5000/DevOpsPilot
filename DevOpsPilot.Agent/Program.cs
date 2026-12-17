using System.Net.Http.Json;

var http = new HttpClient { BaseAddress = new Uri("https://localhost:7226") };

while (true)
{
    GC.Collect();
    var memory = GC.GetGCMemoryInfo();
    var memoryPercent = 100.0 * memory.MemoryLoadBytes / memory.TotalAvailableMemoryBytes;

    var disk = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory) ?? "/");
    var diskPercent = 100.0 * (disk.TotalSize - disk.AvailableFreeSpace) / disk.TotalSize;

    Console.WriteLine($"Mémoire : {memoryPercent:F0} % | Disque : {diskPercent:F0} %");

    try
    {
        var servers = await http.GetFromJsonAsync<List<ServerInfo>>("/api/servers");
        if (servers is { Count: > 0 })
        {
            var response = await http.PostAsJsonAsync("/api/agent/metrics",
                new { serverId = servers[0].Id, memoryPercent, diskPercent });
            Console.WriteLine($"Envoi : {(int)response.StatusCode}");
        }
        else Console.WriteLine("Aucun serveur enregistré.");
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Erreur API : {ex.Message}");
    }

    await Task.Delay(TimeSpan.FromSeconds(5));
}

record ServerInfo(Guid Id);