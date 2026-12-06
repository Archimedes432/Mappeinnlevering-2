using Mappeinnlevering_2.Models;

namespace Mappeinnlevering_2.Repositories.Interfaces;

public interface IOfferRepository
{
    Task<List<Offer>> GetAllAsync();

    Task<Offer?> GetByIdAsync(int id);
    
    Task<Offer?> GetPendingOfferAsync(
        int listingId,
        string buyerId);

    Task<List<Offer>> GetByListingIdAsync(int listingId);

    Task AddAsync(Offer offer);

    void Update(Offer offer);

    Task SaveChangesAsync();
}
