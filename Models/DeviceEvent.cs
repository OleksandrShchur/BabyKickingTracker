namespace BabyKickingTracker.Api.Models;

public sealed class DeviceEvent
{
    public long Id { get; set; }

    public required string UserDeviceName { get; set; }

    public DateTimeOffset DateTime { get; set; }
}
