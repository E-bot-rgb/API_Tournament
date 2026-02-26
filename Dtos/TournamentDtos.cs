using System.ComponentModel.DataAnnotations;

namespace GameTournamentAPI.Dtos;

public class TournamentCreateDTO
{
    [Required(ErrorMessage = "Title is required.")]
    [MinLength(3, ErrorMessage = "Title must be at least 3 characters.")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "MaxPlayers must be at least 1.")]
    public int MaxPlayers { get; set; }

    [FutureDate(ErrorMessage = "Date must be in the future.")]
    public DateTime Date { get; set; }
}

public class TournamentUpdateDTO
{
    [Required(ErrorMessage = "Title is required.")]
    [MinLength(3, ErrorMessage = "Title must be at least 3 characters.")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "MaxPlayers must be at least 1.")]
    public int MaxPlayers { get; set; }

    [FutureDate(ErrorMessage = "Date must be in the future.")]
    public DateTime Date { get; set; }
}

public class TournamentResponseDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int MaxPlayers { get; set; }
    public DateTime Date { get; set; }
}

public class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime dateTime)
            return dateTime > DateTime.Now;
        return false;
    }
}