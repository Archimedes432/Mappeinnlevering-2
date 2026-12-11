namespace Bruktborsen.Client.Models;

public class UpdateListingDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Price { get; set; }
    public string Condition { get; set; } = "Used";
    public string? ImageUrl { get; set; }
}