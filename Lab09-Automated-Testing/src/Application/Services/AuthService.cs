using Ecommerce.Application.Abstractions;
using Ecommerce.Application.Dtos;
using Ecommerce.Domain;

namespace Ecommerce.Application.Services;

public sealed class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(
        IUserRepository users,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var fullName = request.FullName?.Trim() ?? string.Empty;
        var email = (request.Email?.Trim() ?? string.Empty).ToLowerInvariant();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("A valid email address is required.", nameof(request));
        }

        if (password.Length < 6)
        {
            throw new ArgumentException("Password must be at least 6 characters.", nameof(request));
        }

        if (await _users.EmailExistsAsync(email, cancellationToken))
        {
            throw new InvalidOperationException("An account with this email already exists.");
        }

        // Public registration always assigns the Customer role; never trust client-supplied roles.
        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = _hasher.Hash(password),
            Role = "Customer",
            CreatedUtc = DateTime.UtcNow
        };

        await _users.AddAsync(user, cancellationToken);
        var (token, expiresAtUtc) = _jwt.GenerateToken(user);

        return new AuthResponse(token, expiresAtUtc, user.Email, user.FullName, user.Role);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = (request.Email?.Trim() ?? string.Empty).ToLowerInvariant();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var user = await _users.GetByEmailAsync(email, cancellationToken);
        if (user is null || !_hasher.Verify(password, user.PasswordHash))
        {
            return null;
        }

        var (token, expiresAtUtc) = _jwt.GenerateToken(user);
        return new AuthResponse(token, expiresAtUtc, user.Email, user.FullName, user.Role);
    }

    public async Task<UserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : new UserProfileDto(user.Id, user.FullName, user.Email, user.Role);
    }
}
