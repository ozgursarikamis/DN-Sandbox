using Microsoft.AspNetCore.Mvc;

namespace CancellationTokenExample.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class ExportController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        await Task.Delay(100);
        return Ok(new { Message = "Api is working" });
    }
}