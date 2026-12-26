# ADR-0005: Automated End-to-End Browser Testing with Selenium WebDriver & xUnit

- **Status:** Accepted
- **Date:** 2026-12-09

## Context
The e-commerce application spans a Blazor Interactive Server web UI (`Presentation.Web` + `Presentation.Shared`), an ASP.NET Core Minimal API (`Ecommerce.Api`) with JWT Bearer authentication and role-based authorization, and EF Core SQLite persistence (`Infrastructure`). Manual verification via Swagger or clicking through the browser does not scale and is prone to regressions across authentication, RBAC (`401` vs `403`), and product CRUD flows. We need automated end-to-end UI tests that verify the real running stack in a real browser.

## Decision
1. **Use Selenium WebDriver (`Selenium.WebDriver 4.31.0` + `Selenium.Support 4.31.0`) with xUnit (`xunit 2.9.3`)** in a dedicated test project `tests/Ecommerce.UiTests` inside the `.NET 10` solution.
2. **Keep tests completely decoupled from internal implementation**:
   - `Ecommerce.UiTests` has zero project references to `Domain`, `Application`, `Infrastructure`, or `Ecommerce.Api`; it acts strictly as a black-box browser user interacting with `Presentation.Web` over HTTP/SignalR.
   - Semantic `id` attributes are added to interactive inputs, buttons, and alerts in `Account.razor` and `Products.razor` to avoid brittle CSS/XPath selectors.
3. **Use Selenium 4's built-in Selenium Manager with headless Chrome (`--headless=new`)**:
   - Automatically matches ChromeDriver to the locally installed Google Chrome version without committing binary drivers.
   - Supports optional headed execution (`TEST_HEADLESS=false`) and automated PNG screenshot capture (`TEST_SCREENSHOT_DIR`).
4. **Use explicit waits (`WebDriverWait`) and SPA navigation (`NavLink`) for Blazor Server**:
   - Because `ITokenStore` is scoped per Blazor Interactive Server circuit, navigating between `/account` and `/products` via sidebar `<NavLink>` preserves the authenticated session, while a full `GoToUrl` cleanly isolates each test case with a fresh circuit.

## Consequences
- **Pros:** Entire solution (API, UI, and browser tests) stays unified in C# / `.NET 10` and runs with a single `dotnet test` command; Selenium is industry-standard and W3C WebDriver-compliant; black-box tests prove full-stack integration (UI → SignalR → HttpClient → JWT API → EF Core → SQLite).
- **Cons / Trade-offs:** Requires the API and Web host to be running before executing UI tests (or started via CI/test harness); Blazor Server requires waiting for the SignalR circuit handshake after initial SSR HTML load; Playwright offers built-in auto-waiting and trace viewers, whereas Selenium requires explicit `WebDriverWait` helpers (mitigated by `WebDriverFixture`).
