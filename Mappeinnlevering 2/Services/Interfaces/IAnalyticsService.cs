

using Mappeinnlevering_2.DTOs;
using Mappeinnlevering_2.Models;
using Mappeinnlevering_2.Models.Enums;

namespace Mappeinnlevering_2.Services.Interfaces;

public interface IAnalyticsService
{
    Task<PriceSuggestionDto?> GetPriceSuggestionAsync(int categoryId, Condition condition);
    Task<PriceEvaluationDto?> EvaluateListingPriceAsync(int listingId);

    Task<CategoryStatsDto?> GetCategoryStatsAsync(int categoryId);

    Task<List<CategoryStatsDto>> GetOverviewAsync();

    Task<PriceHistoryDto> GetPriceHistoryAsync(int listingId);
}
