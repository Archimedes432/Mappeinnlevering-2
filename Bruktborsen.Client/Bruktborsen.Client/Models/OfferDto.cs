namespace Bruktborsen.Client.Models;

public class OfferDto
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string BuyerId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}