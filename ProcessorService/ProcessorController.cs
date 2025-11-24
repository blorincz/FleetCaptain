using Dapr;
using Dapr.Client;
using Microsoft.AspNetCore.Mvc;

namespace ProcessorService.Controllers;

[ApiController]
[Route("api/processor")]
public class ProcessorController : ControllerBase
{
    private readonly DaprClient _dapr;

    public ProcessorController(DaprClient dapr)
    {
        _dapr = dapr;
    }

    // Dapr listens to "gps-events" on the "pubsub" component
    // and forwards the HTTP request here.
    [Topic("pubsub", "gps-events")]
    [HttpPost("process")]
    public async Task<IActionResult> ProcessEvent([FromBody] TelemetryData data)
    {
        Console.WriteLine($"PROCESSING: Truck {data.TruckId} is moving at {data.Speed} mph.");

        // LOGIC: Update the "Current State" in Redis
        // We use the "statestore" component defined in YAML
        await _dapr.SaveStateAsync("statestore", $"truck:{data.TruckId}", data);

        return Ok();
    }
}

public record TelemetryData(string TruckId, double Lat, double Lon, int Speed);