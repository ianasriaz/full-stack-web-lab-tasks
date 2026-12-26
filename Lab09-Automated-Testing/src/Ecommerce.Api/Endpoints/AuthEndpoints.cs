using System.Security.Claims;
using Ecommerce.Application.Dtos;
using Ecommerce.Application.Services;

namespace Ecommerce.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            AuthService service,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var response = await service.RegisterAsync(request, cancellationToken);
                return Results.Created("/api/auth/me", response);
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
            catch (InvalidOperationException exception)
            {
                return Results.Conflict(new { error = exception.Message });
            }
        }).AllowAnonymous();

        group.MapPost("/login", async (
            LoginRequest request,
            AuthService service,
            CancellationToken cancellationToken) =>
        {
            var response = await service.LoginAsync(request, cancellationToken);
            return response is null
                ? Results.Unauthorized()
                : Results.Ok(response);
        }).AllowAnonymous();

        group.MapGet("/me", async (
            ClaimsPrincipal principal,
            AuthService service,
            CancellationToken cancellationToken) =>
        {
            var idClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var profile = await service.GetProfileAsync(userId, cancellationToken);
            return profile is null ? Results.NotFound() : Results.Ok(profile);
        }).RequireAuthorization();

        return app;
    }
}
