using GameTournamentAPI.Dtos;
using GameTournamentAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameTournamentAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService _tournamentService;

    public TournamentsController(ITournamentService tournamentService)
    {
        _tournamentService = tournamentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TournamentResponseDTO>>> GetAll([FromQuery] string? search)
    {
        var tournaments = await _tournamentService.GetAllAsync(search);
        return Ok(tournaments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TournamentResponseDTO>> GetById(int id)
    {
        var tournament = await _tournamentService.GetByIdAsync(id);

        if (tournament == null)
            return NotFound(new { message = $"Tournament with id {id} was not found." });

        return Ok(tournament);
    }

    [HttpPost]
    public async Task<ActionResult<TournamentResponseDTO>> Create(TournamentCreateDTO dto)
    {
        var created = await _tournamentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TournamentResponseDTO>> Update(int id, TournamentUpdateDTO dto)
    {
        var updated = await _tournamentService.UpdateAsync(id, dto);

        if (updated == null)
            return NotFound(new { message = $"Tournament with id {id} was not found." });

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _tournamentService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = $"Tournament with id {id} was not found." });

        return NoContent();
    }
}