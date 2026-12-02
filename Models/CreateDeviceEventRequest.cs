using System.ComponentModel.DataAnnotations;

namespace BabyKickingTracker.Api.Models;

public sealed class CreateDeviceEventRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string? UserDeviceName { get; init; }

    [Required]
    public DateTimeOffset? DateTime { get; init; }
}
