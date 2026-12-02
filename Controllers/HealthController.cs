using Microsoft.AspNetCore.Mvc;

namespace BabyKickingTracker.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpHead]
    [HttpGet]
    public IActionResult Head() => Ok();
}
