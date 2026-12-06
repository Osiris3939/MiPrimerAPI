using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExternalController : ControllerBase
{
    private readonly ExternalApiService _apiService;

    public ExternalController(ExternalApiService apiService)
    {
        _apiService = apiService;
    }

    // GET /api/external/users?page=1 -> Devuelve usuarios deserializados en List<User>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int page = 1)
    {
        try
        {
            var users = await _apiService.GetUsersAsync(page);
            return Ok(users);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });
        }
    }

    // GET /api/external/users/raw?page=1 -> Devuelve el JSON original de reqres.in
    [HttpGet("users/raw")]
    public async Task<IActionResult> GetUsersRaw([FromQuery] int page = 1)
    {
        try
        {
            var rawJson = await _apiService.GetUsersRawAsync(page);
            return Content(rawJson, "application/json");
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });
        }
    }
}
