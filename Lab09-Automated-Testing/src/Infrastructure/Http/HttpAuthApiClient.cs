using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ecommerce.Application.Abstractions;
using Ecommerce.Application.Dtos;

namespace Ecommerce.Infrastructure.Http;

public sealed class HttpAuthApiClient : IAuthApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ITokenStore _tokenStore;

    public HttpAuthApiClient(HttpClient httpClient, ITokenStore tokenStore)
    {
        _httpClient = httpClient;
        _tokenStore = tokenStore;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(response, cancellationToken));
        }

        var session = await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty authentication response.");
        _tokenStore.SetSession(session);
        return session;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(await ReadErrorMessageAsync(response, cancellationToken));
        }

        var session = await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty authentication response.");
        _tokenStore.SetSession(session);
        return session;
    }

    public async Task<UserProfileDto?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.Token))
        {
            return null;
        }

        using var message = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.Token);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<UserProfileDto>(cancellationToken);
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return string.IsNullOrWhiteSpace(body)
            ? $"Authentication failed with status {(int)response.StatusCode}."
            : body;
    }
}
