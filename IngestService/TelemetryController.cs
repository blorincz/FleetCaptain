using Dapr.Client;
using Microsoft.AspNetCore.Mvc;

namespace IngestService.Controllers;

[ApiController]
[Route("api/telemetry")]
public class TelemetryController : ControllerBase
{
    private readonly DaprClient _dapr;

    public TelemetryController(DaprClient dapr)
    {
        _dapr = dapr;
    }

    [HttpPost]
    public async Task<IActionResult> PostTelemetry([FromBody] TelemetryData data)
    {
        Console.WriteLine($"Received GPS: {data.TruckId} at {data.Lat}/{data.Lon}");

        // 1. Publish to the "pubsub" component defined in YAML
        // 2. Send to topic "gps-events"
        await _dapr.PublishEventAsync("pubsub", "gps-events", data);

        return Ok(new { status = "Published" });
    }
}

public record TelemetryData(string TruckId, double Lat, double Lon, int Speed);