# Lab 07 — Viva Preparation

### 1. What is a JWT and what are its 3 parts?
A **JSON Web Token (JWT)** is a compact, URL-safe token (`header.payload.signature`) used for stateless authentication:
- **Header:** Algorithm (`HS256`) and token type (`JWT`).
- **Payload (Claims):** User identity and metadata (`sub`, `email`, `name`, `role`, `exp`, `iss`, `aud`). Base64Url-encoded, **not encrypted** — anyone can read it, so never put secrets or passwords inside.
- **Signature:** `HMACSHA256(base64Url(header) + "." + base64Url(payload), secretKey)`. Guarantees the token was issued by our API and has not been tampered with.

### 2. Why is JWT called "stateless" authentication?
The server does not store session IDs in memory or a database. On each request, the `JwtBearer` middleware validates the signature, issuer, audience, and expiration (`exp`) locally using the signing key, and builds `ClaimsPrincipal` directly from the token claims.

### 3. What is the difference between `401 Unauthorized` and `403 Forbidden`?
- **`401 Unauthorized`:** Missing, malformed, or expired JWT — the API does not know *who* you are. (Example: calling `POST /api/products` or `GET /api/orders` with no `Authorization: Bearer` header.)
- **`403 Forbidden`:** Valid JWT, so the API knows who you are, but your `role` claim lacks permission. (Example: a `Customer` calling `POST /api/products`, which requires the `AdminOnly` policy.)

### 4. Why do we hash passwords with PBKDF2 and a random salt instead of SHA-256?
Plain SHA-256 is fast and vulnerable to rainbow tables and GPU brute-force. `Pbkdf2PasswordHasher` uses `Rfc2898DeriveBytes.Pbkdf2` with a unique 16-byte random salt per user and 100,000 iterations of SHA-256, plus `CryptographicOperations.FixedTimeEquals` to prevent timing attacks.

### 5. Why does `Domain` / `Application` not reference `JwtBearer` or `System.IdentityModel.Tokens.Jwt`?
To preserve **Clean Architecture**: `Application` only depends on interfaces (`IJwtTokenGenerator`, `IPasswordHasher`, `IUserRepository`, `ITokenStore`). Token signing and password hashing live in `Infrastructure`, while HTTP Bearer middleware lives in `Ecommerce.Api`.

### 6. Why does public registration hardcode `Role = "Customer"`?
Preventing privilege escalation: a client must never be allowed to pass `"role": "Admin"` in `POST /api/auth/register`. Admin accounts are seeded or provisioned separately (`DbInitializer.SeedAdminAsync`).

### 7. What happens if `UseAuthorization()` is placed before `UseAuthentication()`?
`HttpContext.User` would still be anonymous when authorization runs, causing every protected endpoint to fail with `401` even when a valid Bearer token is sent. `UseAuthentication()` must always run first.
