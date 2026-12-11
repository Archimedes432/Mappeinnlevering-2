namespace Bruktborsen.Client.Services;

public class AuthenticationStateService
{
    public bool IsLoggedIn { get; set; }

    public event Action? StateChanged;

    public void SetLoggedIn()
    {
        IsLoggedIn = true;
        StateChanged?.Invoke();
    }

    public void SetLoggedOut()
    {
        IsLoggedIn = false;
        StateChanged?.Invoke();
    }
}