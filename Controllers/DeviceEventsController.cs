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

        var deviceName = request.UserDeviceName.Trim();
        var requestedDateTime = request.DateTime!.Value;
        var lastDateTime = await db.DeviceEvents
            .AsNoTracking()
            .Where(record => record.UserDeviceName == deviceName)
            .OrderByDescending(record => record.DateTime)
            .Select(record => (DateTimeOffset?)record.DateTime)
            .FirstOrDefaultAsync(cancellationToken);

        if (lastDateTime is not null)
        {
            var nextAllowedDateTime = lastDateTime.Value.AddMinutes(5);
            if (requestedDateTime < nextAllowedDateTime)
            {
                var waitSeconds = (int)Math.Clamp(
                    Math.Ceiling((nextAllowedDateTime - requestedDateTime).TotalSeconds),
                    1d,
                    int.MaxValue);

                Response.Headers["Retry-After"] = waitSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    error = "A device event can only be saved once every 5 minutes.",
                    nextAllowedDateTime,
                    retryAfterSeconds = waitSeconds
                });
            }
        }

        var item = new DeviceEvent
        {
            UserDeviceName = deviceName,
            DateTime = requestedDateTime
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
