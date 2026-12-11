using Bruktborsen.Client.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Bruktborsen.Client.Services;

public class CategoryService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public CategoryService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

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

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        return await _httpClient
                   .GetFromJsonAsync<List<CategoryDto>>("api/categories")
               ?? [];
    }

    public async Task CreateAsync(CreateCategoryDto category)
    {
        await ApplyTokenAsync();

        var response =
            await _httpClient.PostAsJsonAsync(
                "api/categories",
                category);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        await ApplyTokenAsync();
        
        var response = await _httpClient.DeleteAsync($"api/categories/{id}");
        
        response.EnsureSuccessStatusCode();
    }
}