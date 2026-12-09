# Lab 07 — Implementation Log

## 1. Domain
- Added `src/Domain/User.cs` (`Id`, `FullName`, `Email`, `PasswordHash`, `Role`, `CreatedUtc`).

## 2. Application
- Added `src/Application/Dtos/AuthDtos.cs` (`RegisterRequest`, `LoginRequest`, `AuthResponse`, `UserProfileDto`).
- Added abstractions: `IUserRepository`, `IPasswordHasher`, `IJwtTokenGenerator`, `ITokenStore`, `IAuthApiClient`.
- Added `src/Application/Services/AuthService.cs` (`RegisterAsync`, `LoginAsync`, `GetProfileAsync`), enforcing email normalization, minimum password length, duplicate check, and hardcoded `"Customer"` role on public registration.

## 3. Infrastructure
- Added `System.IdentityModel.Tokens.Jwt` (`8.14.0`) to `Infrastructure.csproj`.
- Added `UserConfiguration`, `UserRepository`, `DbInitializer.SeedAdminAsync`, and EF Core migration `20261115160000_AddUsers` (+ updated `EcommerceDbContextModelSnapshot`).
- Added `JwtOptions`, `JwtTokenGenerator` (HMAC-SHA256), `Pbkdf2PasswordHasher` (`Rfc2898DeriveBytes.Pbkdf2` SHA-256, 100k iterations, fixed-time comparison), and `InMemoryTokenStore`.
- Updated `HttpProductApiClient` to attach `Authorization: Bearer <token>` on write calls and added `HttpAuthApiClient`.

## 4. API (`Ecommerce.Api`)
- Added `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.0`) and `Jwt` settings in `appsettings.json`.
- Configured `AddAuthentication` + `AddJwtBearer`, `AdminOnly` authorization policy, `UseAuthentication` / `UseAuthorization`, and startup admin seeding in `Program.cs`.
- Added `AuthEndpoints` (`/api/auth/register`, `/api/auth/login`, `/api/auth/me`) and protected `/api/products` writes (`AdminOnly`) and `/api/orders` (`RequireAuthorization`).

## 5. Presentation (`Presentation.Shared` & `Presentation.Web`)
- Added `/account` page (`Account.razor`) for sign-in, registration, `/api/auth/me` verification, token inspection, and sign-out.
- Updated `Products.razor` to display clear messages on `401` and `403`, and updated `NavMenu.razor` + `Presentation.Web/Program.cs` to wire `ITokenStore` and `IAuthApiClient`.
