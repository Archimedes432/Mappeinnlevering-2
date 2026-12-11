using System.Net.Http.Headers;
using System.Net.Http.Json;
using Bruktborsen.Client.Models;

namespace Bruktborsen.Client.Services;

public class OfferService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public OfferService(HttpClient httpClient, AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private async Task ApplyTokenAsync()
    {
        await _authService.LoadTokenAsync();

        if (!string.IsNullOrEmpty(_authService.AccessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authService.AccessToken);
        }
    }

    public async Task CreateAsync(int listingId, CreateOfferDto offer)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PostAsJsonAsync($"api/offers/{listingId}", offer);
        
        response.EnsureSuccessStatusCode();
    }

    public async Task WithdrawAsync(int id)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PostAsync($"api/offers/{id}/withdraw", null);
        
        response.EnsureSuccessStatusCode();
    }

    public async Task AcceptAsync(int id)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PostAsync($"api/offers/{id}/accept", null);
        
        response.EnsureSuccessStatusCode();
    }
    
    public async Task RejectAsync(int id)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.PostAsync($"api/offers/{id}/reject", null);
        
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<OfferDto>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<OfferDto>>($"api/offers") ?? [];
    }
}