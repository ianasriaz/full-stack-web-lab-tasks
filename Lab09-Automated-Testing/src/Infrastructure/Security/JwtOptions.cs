namespace Ecommerce.Infrastructure.Security;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "Ecommerce.Api";

    public string Audience { get; set; } = "Ecommerce.Clients";

    public string Key { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 60;
}
