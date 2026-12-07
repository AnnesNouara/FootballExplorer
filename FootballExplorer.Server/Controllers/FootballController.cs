
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FootballExplorer.Server.Services;

namespace FootballExplorer.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FootballController : ControllerBase
{
    private readonly FootballApiService _footballApiService;

    public FootballController(FootballApiService footballApiService)
    {
        _footballApiService = footballApiService;
    }

    [HttpGet("competitions")]
    public async Task<IActionResult> GetCompetitions()
    {
        try
        {
            var competitions = await _footballApiService.GetAsync("competitions");

            return Ok(competitions);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                message = "Unable to retrieve football data.",
                details = ex.Message
            });
        }
        catch (JsonException)
        {
            return StatusCode(502, new
            {
                message = "The football API returned invalid data."
            });
        }
    }

    [HttpGet("competitions/{competitionId}/teams")]
    public async Task<IActionResult> GetTeams(int competitionId)
    {
        try
        {
            var teams = await _footballApiService.GetAsync(
                $"competitions/{competitionId}/teams");

            return Ok(teams);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                message = "Unable to retrieve teams.",
                details = ex.Message
            });
        }
        catch (JsonException)
        {
            return StatusCode(502, new
            {
                message = "The football API returned invalid team data."
            });
        }
    }

    [HttpGet("competitions/{competitionId}/matches")]
    public async Task<IActionResult> GetMatches(int competitionId)
    {
        try
        {
            var matches = await _footballApiService.GetAsync(
                $"competitions/{competitionId}/matches");

            return Ok(matches);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                message = "Unable to retrieve matches.",
                details = ex.Message
            });
        }
        catch (JsonException)
        {
            return StatusCode(502, new
            {
                message = "The football API returned invalid match data."
            });
        }
    }

    [HttpGet("competitions/{competitionId}/standings")]
    public async Task<IActionResult> GetStandings(int competitionId)
    {
        try
        {
            var standings = await _footballApiService.GetAsync(
                $"competitions/{competitionId}/standings");

            return Ok(standings);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                message = "Unable to retrieve league standings.",
                details = ex.Message
            });
        }
        catch (JsonException)
        {
            return StatusCode(502, new
            {
                message = "The football API returned invalid standings data."
            });
        }
    }
}
