using Ecommerce.Application.Dtos;

namespace Ecommerce.Application.Abstractions;

public interface IAuthApiClient
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<UserProfileDto?> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}
