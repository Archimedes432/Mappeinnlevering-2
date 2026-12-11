using System.Net.Http.Headers;
using System.Net.Http.Json;
using Bruktborsen.Client.Models;

namespace Bruktborsen.Client.Services;

public class FavoriteService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public FavoriteService(HttpClient httpClient, AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<FavoriteDto>> GetFavoritesAsync()
    {
        await ApplyTokenAsync();
        
        return await _httpClient.GetFromJsonAsync<List<FavoriteDto>>("api/favorites") ?? [];
    }

    public async Task<bool> AddFavoriteAsync(int listingId)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PostAsync($"api/favorites/{listingId}", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemoveFavoriteAsync(int listingId)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.DeleteAsync($"api/favorites/{listingId}");
        return response.IsSuccessStatusCode;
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