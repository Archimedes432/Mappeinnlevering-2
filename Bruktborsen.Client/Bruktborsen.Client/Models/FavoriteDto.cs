using Bruktborsen.Client.Models.Enums;

namespace Bruktborsen.Client.Models;

public class FavoriteDto
{
    public int ListingId { get; set; }
    public string Title { get; set; }
    public int Price { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}