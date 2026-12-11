using System.Net.Http.Json;
using Bruktborsen.Client.Models;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Bruktborsen.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ProtectedSessionStorage _sessionStorage;
    private readonly AuthenticationStateService _authState;
    
    public AuthService(HttpClient httpClient,  ProtectedSessionStorage sessionStorage, AuthenticationStateService authState)
    {
        _httpClient = httpClient;
        _sessionStorage = sessionStorage;
        _authState = authState;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

        if (result != null)
        {
            AccessToken = result.AccessToken;
            
            ApplyToken();
            
            await _sessionStorage.SetAsync("token", result.AccessToken);

            _authState.SetLoggedIn();
        }
        
        return result;
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        await LoadTokenAsync();
        return await _httpClient.GetFromJsonAsync<UserDto>("api/auth/me");
    }
    
    public string? AccessToken { get; private set; }

    public void ApplyToken()
    {
        if (!string.IsNullOrEmpty(AccessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
        }
    }

    public async Task LoadTokenAsync()
    {
        var token = await _sessionStorage.GetAsync<string>("token");

        if (token.Success && !String.IsNullOrWhiteSpace(token.Value))
        {
            AccessToken = token.Value;
            ApplyToken();
        }
    }

    public async Task<string> RegisterAsync(RegistrationDto registrationDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", registrationDto);

        if (response.IsSuccessStatusCode)
        {
            return "Ok";
        }
        var error = await response.Content.ReadAsStringAsync();

        if (error.Contains("DuplicateUserName"))
        {
            return "Det finnes allerede en bruker med denne e-postadressen.";
        }

        return "Registrering mislyktes.";
    }

    public async Task LogoutAsync()
    {
        AccessToken = null;

        _authState.SetLoggedOut();
        _httpClient.DefaultRequestHeaders.Authorization = null;

        await _sessionStorage.DeleteAsync("token");
    }
    
}