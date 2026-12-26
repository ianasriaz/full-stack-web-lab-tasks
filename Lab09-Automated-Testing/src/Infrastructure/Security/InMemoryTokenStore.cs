using Ecommerce.Application.Abstractions;
using Ecommerce.Application.Dtos;

namespace Ecommerce.Infrastructure.Security;

public sealed class InMemoryTokenStore : ITokenStore
{
    public AuthResponse? CurrentSession { get; private set; }

    public string? Token => CurrentSession?.Token;

    public bool IsAuthenticated => CurrentSession is not null && CurrentSession.ExpiresAtUtc > DateTime.UtcNow;

    public event Action? Changed;

    public void SetSession(AuthResponse session)
    {
        CurrentSession = session;
        Changed?.Invoke();
    }

    public void Clear()
    {
        CurrentSession = null;
        Changed?.Invoke();
    }
}
