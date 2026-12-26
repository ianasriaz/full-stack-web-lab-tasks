# Lab 09 — Viva Preparation

### 1. What is Selenium WebDriver and how does it work?
Selenium WebDriver is a W3C-standard browser automation framework. Our C# xUnit test code sends HTTP commands (navigate, locate element, click, type, screenshot) using the WebDriver protocol to ChromeDriver, which drives a real Google Chrome browser instance. Selenium 4's **Selenium Manager** automatically resolves the matching ChromeDriver binary for the installed Chrome version.

### 2. Why did you choose end-to-end UI testing with Selenium instead of only unit tests?
Unit tests verify isolated classes (`ProductService`, `AuthService`) with mocked dependencies, whereas Selenium E2E tests verify the **entire vertical stack** as a real user experiences it: Blazor Interactive Server UI → SignalR circuit → `HttpProductApiClient`/`HttpAuthApiClient` → ASP.NET Core Minimal API → JWT Bearer middleware → EF Core → SQLite.

### 3. Why use explicit waits (`WebDriverWait`) instead of `Thread.Sleep` or implicit waits?
`WebDriverWait` polls the DOM until a specific condition becomes true (e.g., an alert or table row appears after an async API call) and continues immediately once satisfied. Fixed `Thread.Sleep` slows tests down and still flakes on slower machines; mixing implicit and explicit waits causes unpredictable timeouts.

### 4. How does Blazor Interactive Server affect Selenium tests?
Two important behaviors:
1. **Circuit-scoped state (`InMemoryTokenStore`):** Clicking a `<NavLink>` in the sidebar performs SPA navigation over the existing SignalR circuit, preserving the logged-in JWT session. Calling `Driver.Navigate().GoToUrl(...)` triggers a full reload and starts a new circuit, giving each test clean session isolation.
2. **`@bind` synchronization:** Blazor updates `@bind` fields on the DOM `change` event (blur), so our `SetInputValue` helper sends `Keys.Tab` after typing before clicking submit.

### 5. Why did you add `id` attributes to `Account.razor` and `Products.razor`?
Locating elements by semantic `id` (e.g. `login-email`, `product-save-btn`, `products-error`) is faster, self-documenting, and resilient to CSS/layout changes compared to brittle absolute XPaths.

### 6. How did your test suite verify Role-Based Access Control (RBAC)?
Across three distinct test cases:
- **TC-03 (Anonymous → 401):** Creating a product without signing in displays `"Please sign in on the Account page to manage products."`
- **TC-05 (Customer → 403):** Registering a new customer (auto-assigned `Customer` role), navigating to `/products`, and attempting to create a product displays `"Admin role is required to create, update, or delete products."`
- **TC-07 (Admin → 201/200/204):** Signing in as `admin@ecommerce.local` succeeds across Create, Update, and Delete, with live verification in the catalog table.

### 7. Why does `Ecommerce.UiTests` have no project references to `Domain`, `Application`, or `Infrastructure`?
Black-box testing discipline: UI tests should depend only on the public user interface contract, not internal C# types or database internals. This also ensures the test suite stays cleanly decoupled from Clean Architecture layers.
