using GameTournamentAPI.Data;
using GameTournamentAPI.Dtos;
using GameTournamentAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTournamentAPI.Services;

public class TournamentService : ITournamentService
{
    private readonly AppDbContext _context;

    public TournamentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TournamentResponseDTO>> GetAllAsync(string? search)
    {
        var query = _context.Tournaments.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t => t.Title.Contains(search));
        }

        var tournaments = await query.ToListAsync();
        return tournaments.Select(MapToResponseDTO);
    }

    public async Task<TournamentResponseDTO?> GetByIdAsync(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return null;
        return MapToResponseDTO(tournament);
    }

    public async Task<TournamentResponseDTO> CreateAsync(TournamentCreateDTO dto)
    {
        var tournament = new Tournament
        {
            Title = dto.Title,
            Description = dto.Description,
            MaxPlayers = dto.MaxPlayers,
            Date = dto.Date
        };

        _context.Tournaments.Add(tournament);
        await _context.SaveChangesAsync();

        return MapToResponseDTO(tournament);
    }

    public async Task<TournamentResponseDTO?> UpdateAsync(int id, TournamentUpdateDTO dto)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return null;

        tournament.Title = dto.Title;
        tournament.Description = dto.Description;
        tournament.MaxPlayers = dto.MaxPlayers;
        tournament.Date = dto.Date;

        await _context.SaveChangesAsync();

        return MapToResponseDTO(tournament);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tournament = await _context.Tournaments.FindAsync(id);
        if (tournament == null) return false;

        _context.Tournaments.Remove(tournament);
        await _context.SaveChangesAsync();

        return true;
    }

    private static TournamentResponseDTO MapToResponseDTO(Tournament t)
    {
        return new TournamentResponseDTO
        {
            Id = t.Id,
            Title = t.Title,
            MaxPlayers = t.MaxPlayers,
            Date = t.Date
        };
    }
}