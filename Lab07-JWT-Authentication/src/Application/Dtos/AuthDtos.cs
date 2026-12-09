namespace Ecommerce.Application.Dtos;

public record RegisterRequest(string FullName, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    string Email,
    string FullName,
    string Role);

public record UserProfileDto(int Id, string FullName, string Email, string Role);
