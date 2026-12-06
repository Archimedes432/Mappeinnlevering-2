using Mappeinnlevering_2.Models.Enums;

namespace Mappeinnlevering_2.Models;

public class Offer
{
    public int Id { get; set; }
    
    public int ListingId { get; set; }
    
    public string BuyerId { get; set; } = string.Empty;
    
    public int Amount { get; set; }
    
    public OfferStatus Status { get; set; }
    
    public DateTime CreatedDate { get; set; }
    
    public Listing? Listing { get; set; }
    
    public ApplicationUser?  Buyer { get; set; }
}
