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
    // GET /api/device-event-info/today?deviceName=...
    [HttpGet("today")]
    public async Task<ActionResult<TodayDeviceEventsResponse>> GetToday(
        [FromQuery, Required] string deviceName,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        var events = await db.DeviceEvents
            .AsNoTracking()
            .Where(item => item.UserDeviceName == deviceName.Trim()
                && item.DateTime.Year == today.Year
                && item.DateTime.Month == today.Month
                && item.DateTime.Day == today.Day)
            .OrderBy(item => item.DateTime)
            .Select(item => item.DateTime)
            .ToListAsync(cancellationToken);

        return Ok(new TodayDeviceEventsResponse(today, events));
    }

    // GET /api/device-event-info?deviceName=...
    [HttpGet]
    public async Task<ActionResult<Dictionary<string, int>>> GetAll(
        [FromQuery, Required] string deviceName,
        CancellationToken cancellationToken)
    {
        var counts = await db.DeviceEvents
            .AsNoTracking()
            .Where(item => item.UserDeviceName == deviceName.Trim())
            .GroupBy(item => new
            {
                item.DateTime.Year,
                item.DateTime.Month,
                item.DateTime.Day
            })
            .Select(group => new { group.Key.Year, group.Key.Month, group.Key.Day, Count = group.Count() })
            .OrderBy(group => group.Year)
            .ThenBy(group => group.Month)
            .ThenBy(group => group.Day)
            .ToListAsync(cancellationToken);

        return Ok(counts.ToDictionary(
            group => new DateOnly(group.Year, group.Month, group.Day).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            group => group.Count));
    }
}

public sealed record TodayDeviceEventsResponse(DateOnly Date, IReadOnlyList<DateTimeOffset> Events);
