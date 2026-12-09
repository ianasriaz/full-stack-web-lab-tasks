# ADR-0004: JWT Bearer Authentication & Role-Based Access Control

- **Status:** Accepted
- **Date:** 2026-11-15

## Context
The e-commerce API previously allowed anonymous callers to create, update, and delete products as well as read and create orders. We need stateless authentication and role-based authorization (RBAC) that fit cleanly inside the existing Clean Architecture (`Domain` → `Application` → `Infrastructure` → `Ecommerce.Api` / `Presentation.*`).

## Decision
1. **Use standard JWT Bearer tokens with HMAC-SHA256 (`HS256`)** via `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.0`) in `Ecommerce.Api` and `System.IdentityModel.Tokens.Jwt` (`8.14.0`) in `Infrastructure`.
2. **Keep `Domain` and `Application` free of auth NuGet dependencies**:
   - `Domain` defines `User` (`Id`, `FullName`, `Email`, `PasswordHash`, `Role`, `CreatedUtc`).
   - `Application` defines `IUserRepository`, `IPasswordHasher`, `IJwtTokenGenerator`, `ITokenStore`, `IAuthApiClient`, and `AuthService`.
   - `Infrastructure` implements `Pbkdf2PasswordHasher` (using built-in `Rfc2898DeriveBytes.Pbkdf2` with SHA-256, 16-byte random salt, 100,000 iterations, and constant-time comparison), `JwtTokenGenerator`, `UserRepository`, `InMemoryTokenStore`, and `HttpAuthApiClient`.
3. **Authorization boundaries**:
   - Public (`AllowAnonymous`): `GET /health`, `GET /api/products`, `GET /api/products/{id}`, `GET /api/categories`, `POST /api/auth/register`, `POST /api/auth/login`.
   - Authenticated (`RequireAuthorization()`): `GET /api/auth/me`, `GET /api/orders`, `POST /api/orders`.
   - Admin-only (`RequireAuthorization("AdminOnly")`): `POST /api/products`, `PUT /api/products/{id}`, `DELETE /api/products/{id}`.
4. **Public registration always assigns `"Customer"`**; one default `"Admin"` user (`admin@ecommerce.local` / `Admin123!`) is seeded idempotently on startup via `DbInitializer.SeedAdminAsync`.

## Consequences
- **Pros:** Zero external auth server needed, easy to explain in a viva, `Domain` and `Application` remain framework-agnostic, and `401` vs `403` behavior is immediately testable.
- **Cons / Trade-offs:** `InMemoryTokenStore` is scoped per Blazor Server circuit (refreshing the browser tab clears the in-memory token), and there are no refresh tokens or token revocation lists (kept intentionally simple for coursework).
