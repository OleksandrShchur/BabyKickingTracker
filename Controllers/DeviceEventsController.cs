using System.Security.Cryptography;
using System.Text;
using BabyKickingTracker.Api.Data;
using BabyKickingTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyKickingTracker.Api.Controllers;

[ApiController]
[Route("api/device-events")]
public sealed class DeviceEventsController(AppDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<DeviceEvent>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Create([FromBody] CreateDeviceEventRequest request, CancellationToken cancellationToken)
    {
        var configuredKey = configuration["DeviceApi:ApiKey"];
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "API key is not configured." });
        }

        if (!Request.Headers.TryGetValue("X-API-Key", out var suppliedKey) || !KeysMatch(configuredKey, suppliedKey.ToString()))
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.UserDeviceName))
        {
            ModelState.AddModelError(nameof(request.UserDeviceName), "UserDeviceName is required.");
            return ValidationProblem(ModelState);
        }

        var item = new DeviceEvent
        {
            UserDeviceName = request.UserDeviceName.Trim(),
            DateTime = DateTime.UtcNow.AddHours(2)
        };

        db.DeviceEvents.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        return StatusCode(StatusCodes.Status201Created, item);
    }

    private static bool KeysMatch(string expected, string actual)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var actualBytes = Encoding.UTF8.GetBytes(actual);
        return expectedBytes.Length == actualBytes.Length && CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes);
    }
}
