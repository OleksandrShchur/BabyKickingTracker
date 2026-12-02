using System.ComponentModel.DataAnnotations;
using System.Globalization;
using BabyKickingTracker.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyKickingTracker.Api.Controllers;

[ApiController]
[Route("api/device-event-info")]
public sealed class DeviceEventInfoController(AppDbContext db) : ControllerBase
{
    // GET /api/device-event-info?deviceName=...
    [HttpGet]
    public async Task<ActionResult<Dictionary<string, int>>> GetAll(
        [FromQuery, Required] string deviceName,
        CancellationToken cancellationToken)
    {
        var counts = await db.DeviceEvents
            .AsNoTracking()
            .Where(item => item.UserDeviceName == deviceName.Trim())
            .GroupBy(item => EF.Functions.DateDiffDay(DateTimeOffset.UnixEpoch, item.DateTime))
            .Select(group => new { DayOffset = group.Key, Count = group.Count() })
            .OrderBy(group => group.DayOffset)
            .ToListAsync(cancellationToken);

        var start = DateTimeOffset.UnixEpoch;
        return Ok(counts.ToDictionary(
            group => start.AddDays(group.DayOffset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            group => group.Count));
    }
}
