# Lab 07 — JWT Authentication

## Deliverable
Self-contained solution in [`../../Lab07-JWT-Authentication/`](../../Lab07-JWT-Authentication/) adding stateless JWT Bearer authentication, PBKDF2 password hashing, and role-based authorization (`Customer` vs `Admin`).

## How to Run
```bash
cd Lab07-JWT-Authentication
dotnet build Ecommerce.slnx
dotnet run --project src/Ecommerce.Api --no-launch-profile
```
In a second terminal:
```bash
cd Lab07-JWT-Authentication
dotnet run --project src/Presentation.Web --no-launch-profile
```

## Endpoints Added / Protected
- `POST /api/auth/register` — public, creates a `Customer` account and returns a JWT.
- `POST /api/auth/login` — public, verifies password hash and returns a JWT (`401` on invalid credentials).
- `GET /api/auth/me` — requires valid JWT, returns current user profile from claims + DB.
- `GET /api/orders`, `POST /api/orders` — require valid JWT (`401` when unauthenticated).
- `POST/PUT/DELETE /api/products` — require `"Admin"` role (`401` if unauthenticated, `403` if `Customer`).
- `GET /api/products`, `GET /api/products/{id}`, `GET /api/categories`, `GET /health` — remain public.

## Default Seeded Admin
- **Email:** `admin@ecommerce.local`
- **Password:** `Admin123!`
- **Role:** `Admin`

## Verification Checklist (Run in .NET 10 Environment / Codespaces)
1. `dotnet build Ecommerce.slnx` succeeds with 0 errors.
2. `POST /api/products` without token returns `401 Unauthorized`.
3. `POST /api/auth/register` creates a `Customer` and returns `{ token, expiresAtUtc, email, fullName, role }`.
4. `POST /api/products` with `Customer` token returns `403 Forbidden`.
5. `POST /api/auth/login` as `admin@ecommerce.local` and `POST /api/products` with Admin token returns `201 Created`.
6. Blazor UI `/account` signs in, verifies `/api/auth/me`, and `/products` allows Admin CRUD while showing clear `401`/`403` messages otherwise.
