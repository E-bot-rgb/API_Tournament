using GameTournamentAPI.Dtos;

namespace GameTournamentAPI.Services;

public interface ITournamentService
{
    Task<IEnumerable<TournamentResponseDTO>> GetAllAsync(string? search);
    Task<TournamentResponseDTO?> GetByIdAsync(int id);
    Task<TournamentResponseDTO> CreateAsync(TournamentCreateDTO dto);
    Task<TournamentResponseDTO?> UpdateAsync(int id, TournamentUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}