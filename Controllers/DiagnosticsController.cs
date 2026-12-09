using Microsoft.AspNetCore.Mvc;

namespace CloudTask.Controllers;

[ApiController]
[Route("api/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(ILogger<DiagnosticsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        _logger.LogInformation("Diagnostics ping received");
        return Ok(new { status = "ok" });
    }

    [HttpGet("item/{id:int}")]
    public IActionResult Item(int id)
    {
        _logger.LogWarning("Demo item {ItemId} not found", id);
        return NotFound();
    }
}