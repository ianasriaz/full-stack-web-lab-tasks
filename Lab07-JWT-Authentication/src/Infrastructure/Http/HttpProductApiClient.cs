using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ecommerce.Application.Abstractions;
using Ecommerce.Application.Dtos;

namespace Ecommerce.Infrastructure.Http;

public sealed class HttpProductApiClient : IProductApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ITokenStore _tokenStore;

    public HttpProductApiClient(HttpClient httpClient, ITokenStore tokenStore)
    {
        _httpClient = httpClient;
        _tokenStore = tokenStore;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/categories", cancellationToken)
            ?? new List<CategoryDto>();

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default) =>
        await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products", cancellationToken)
            ?? new List<ProductDto>();

    public Task<ProductDto?> GetProductAsync(int id, CancellationToken cancellationToken = default) =>
        _httpClient.GetFromJsonAsync<ProductDto>($"api/products/{id}", cancellationToken);

    public async Task<ProductDto> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        using var message = CreateAuthorizedRequest(HttpMethod.Post, "api/products", request);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductDto>(cancellationToken)
            ?? throw new InvalidOperationException("The API returned an empty product.");
    }

    public async Task UpdateProductAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        using var message = CreateAuthorizedRequest(HttpMethod.Put, $"api/products/{id}", request);
        var response = await _httpClient.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        using var message = CreateAuthorizedRequest(HttpMethod.Delete, $"api/products/{id}");
        var response = await _httpClient.SendAsync(message, cancellationToken);
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            response.EnsureSuccessStatusCode();
        }
    }

    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string uri, object? body = null)
    {
        var request = new HttpRequestMessage(method, uri);
        if (!string.IsNullOrWhiteSpace(_tokenStore.Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.Token);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return request;
    }
}
