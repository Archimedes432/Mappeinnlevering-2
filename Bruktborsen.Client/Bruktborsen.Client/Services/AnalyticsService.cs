using System.Net.Http.Json;
using System.Net.Http.Headers;
using Bruktborsen.Client.Models;

namespace Bruktborsen.Client.Services;

public class AnalyticsService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;
    
    public AnalyticsService(HttpClient httpClient, AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<CategoryStatsDto>> GetOverviewAsync()
    {
        return await  _httpClient.GetFromJsonAsync<List<CategoryStatsDto>>("api/analytics/overview") ?? [];
    }

    public async Task<CategoryStatsDto?> GetCategoryStatsAsync(int categoryId)
    {
        return await _httpClient.GetFromJsonAsync<CategoryStatsDto>($"api/analytics/category/{categoryId}");
    }

    public async Task<PriceSuggestionDto?> GetPriceSuggestionAsync(
        int categoryId,
        string condition)
    {
        await ApplyTokenAsync();
        
        return await _httpClient.GetFromJsonAsync<PriceSuggestionDto>(
            $"api/analytics/price-suggestion?categoryId={categoryId}&condition={condition}");
    }

    public async Task<PriceHistoryDto?> GetPriceHistoryAsync(
        int listingId)
    {
        return await _httpClient.GetFromJsonAsync<PriceHistoryDto>(
            $"api/analytics/listings/{listingId}/price-history");
    }

    private async Task ApplyTokenAsync()
    {
        await _authService.LoadTokenAsync();

        if (!string.IsNullOrWhiteSpace(_authService.AccessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authService.AccessToken);
        }
    }
}