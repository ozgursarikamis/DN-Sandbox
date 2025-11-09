using Microsoft.AspNetCore.Mvc;

namespace CancellationTokenExample.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class ExportController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ExportDataAsync(CancellationToken token)
    {
        // Register a callback that will be executed if cancellation is requested.
        token.Register(() => Console.WriteLine("Wow! CT is working!!! Request was cancelled."));

        try
        {
            // Simulate a long-running operation.
            await Task.Delay(20_000, token);
            return File(new byte[2], "text/csv", "report.csv");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("The operation was cancelled and the request is terminating.");
            // Return a specific status code for a cancelled operation.
            return StatusCode(499, "Client Closed Request");
        }
    }

    [HttpGet, Route("bad-request")]
    public async Task<IActionResult> SomeRequest()
    {
        await Task.Delay(1);
        return StatusCode(StatusCodes.Status401Unauthorized, new { Message = "This is a bad request" });
    }
}