using System.Net.Http.Json;
using Bruktborsen.Client.Models;
using System.Net.Http.Headers;

namespace Bruktborsen.Client.Services;

public class ListingService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    private async Task ApplyTokenAsync()
    {
        await _authService.LoadTokenAsync();

        if (!string.IsNullOrWhiteSpace(_authService.AccessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    _authService.AccessToken);
        }
    }

    public ListingService(HttpClient httpClient , AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<ListingDto>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ListingDto>>("api/listings") ?? [];
    }

    public async Task<ListingDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ListingDto>($"api/listings/{id}");
    }

    public async Task<List<ListingDto>> GetByUserIdAsync()
    {
        await ApplyTokenAsync();
        
        return await _httpClient.GetFromJsonAsync<List<ListingDto>>($"api/listings/my") ?? [];
    }

    public async Task CreateAsync(CreateListingDto listing)
    {
        await ApplyTokenAsync();

        var response = await _httpClient.PostAsJsonAsync("api/listings", listing);
        
        var content = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> UpdateAsync(int id, UpdateListingDto listing)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PutAsJsonAsync($"api/listings/{id}", listing);
        
        return response.IsSuccessStatusCode;
    }

    public async Task DeleteAsync(int id)
    {
        await ApplyTokenAsync();
        
        await _httpClient.DeleteAsync($"api/listings/{id}");
    }
}