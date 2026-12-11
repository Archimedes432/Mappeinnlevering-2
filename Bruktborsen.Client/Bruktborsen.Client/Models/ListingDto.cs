using Bruktborsen.Client.Models.Enums;

namespace Bruktborsen.Client.Models;

public class ListingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Price { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? SoldDate { get; set; }
    public int? SoldPrice { get; set; }
    public int CategoryId { get; set; }
    public string SellerId { get; set; } = string.Empty;
}