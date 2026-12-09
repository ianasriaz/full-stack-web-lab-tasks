using Ecommerce.Application.Dtos;

namespace Ecommerce.Application.Abstractions;

public interface ITokenStore
{
    AuthResponse? CurrentSession { get; }

    string? Token { get; }

    bool IsAuthenticated { get; }

    event Action? Changed;

    void SetSession(AuthResponse session);

    void Clear();
}
