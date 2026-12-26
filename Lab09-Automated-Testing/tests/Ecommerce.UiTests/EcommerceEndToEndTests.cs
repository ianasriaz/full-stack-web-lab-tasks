using Ecommerce.UiTests.Infrastructure;
using OpenQA.Selenium;

namespace Ecommerce.UiTests;

public sealed class EcommerceEndToEndTests : IClassFixture<WebDriverFixture>
{
    private readonly WebDriverFixture _browser;

    public EcommerceEndToEndTests(WebDriverFixture browser)
    {
        _browser = browser;
    }

    [Fact]
    public void TC01_HomePage_LoadsAndDisplaysNavigationLinks()
    {
        _browser.OpenFreshSession("/");

        var heading = _browser.WaitForVisible(By.TagName("h1"));
        Assert.Equal("E-commerce Catalog", heading.Text.Trim());

        var homeLink = _browser.WaitForVisible(By.CssSelector("nav a[href='']"));
        var productsLink = _browser.WaitForVisible(By.CssSelector("nav a[href='products']"));
        var accountLink = _browser.WaitForVisible(By.CssSelector("nav a[href='account']"));

        Assert.Contains("Home", homeLink.Text);
        Assert.Contains("Products", productsLink.Text);
        Assert.Contains("Account", accountLink.Text);

        _browser.CaptureScreenshot("01_home_page");
    }

    [Fact]
    public void TC02_ProductsPage_LoadsSeededCatalogFromApi()
    {
        _browser.OpenFreshSession("/products");

        var table = _browser.WaitForVisible(By.Id("products-table"));
        _browser.CreateWait().Until(d => d.FindElements(By.CssSelector("#products-table tbody tr")).Count >= 6);

        var rows = table.FindElements(By.CssSelector("tbody tr"));
        Assert.True(rows.Count >= 6, $"Expected at least 6 seeded products, found {rows.Count}.");
        Assert.Contains("Laptop Pro 14", table.Text);
        Assert.Contains("Clean Code", table.Text);
        Assert.Contains("Cotton T-Shirt", table.Text);

        var categoryOptions = _browser.Driver.FindElements(By.CssSelector("#product-category option"));
        Assert.True(categoryOptions.Count >= 3, "Expected at least 3 seeded categories.");

        _browser.CaptureScreenshot("02_products_catalog");
    }

    [Fact]
    public void TC03_ProductsPage_UnauthenticatedCreate_ShowsSignInPrompt()
    {
        _browser.OpenFreshSession("/products");
        _browser.WaitForVisible(By.Id("products-table"));

        _browser.SetInputValue(By.Id("product-name"), "Unauthorized Gadget");
        _browser.SetInputValue(By.Id("product-description"), "Should be rejected without JWT.");
        _browser.SetInputValue(By.Id("product-price"), "49.99");
        _browser.SetInputValue(By.Id("product-stock"), "5");

        _browser.WaitForVisible(By.Id("product-save-btn")).Click();

        var errorAlert = _browser.WaitForVisible(By.Id("products-error"));
        Assert.Contains("Please sign in on the Account page to manage products.", errorAlert.Text);

        _browser.CaptureScreenshot("03_unauthenticated_create_401");
    }

    [Fact]
    public void TC04_AccountPage_InvalidLogin_ShowsErrorAlert()
    {
        _browser.OpenFreshSession("/account");

        _browser.SetInputValue(By.Id("login-email"), "admin@ecommerce.local");
        _browser.SetInputValue(By.Id("login-password"), "WrongPassword123!");
        _browser.WaitForVisible(By.Id("login-btn")).Click();

        var errorAlert = _browser.WaitForVisible(By.Id("account-error"));
        Assert.False(string.IsNullOrWhiteSpace(errorAlert.Text));

        _browser.CaptureScreenshot("04_invalid_login");
    }

    [Fact]
    public void TC05_CustomerFlow_RegisterVerifySessionAndBlockedFromAdminCrud()
    {
        var uniqueEmail = $"customer.{Guid.NewGuid():N}@ecommerce.local";

        _browser.OpenFreshSession("/account");
        _browser.SetInputValue(By.Id("register-name"), "Test Customer");
        _browser.SetInputValue(By.Id("register-email"), uniqueEmail);
        _browser.SetInputValue(By.Id("register-password"), "Customer123!");
        _browser.WaitForVisible(By.Id("register-btn")).Click();

        var roleBadge = _browser.WaitForVisible(By.Id("session-role"));
        Assert.Equal("Customer", roleBadge.Text.Trim());

        var navAccount = _browser.WaitForVisible(By.CssSelector("nav a[href='account']"));
        Assert.Contains("Account (Customer)", navAccount.Text);

        _browser.WaitForVisible(By.Id("verify-profile-btn")).Click();
        var verifiedAlert = _browser.WaitForVisible(By.Id("verified-profile-alert"));
        Assert.Contains(uniqueEmail, verifiedAlert.Text);
        Assert.Contains("role: Customer", verifiedAlert.Text);

        _browser.CaptureScreenshot("05a_customer_registered");

        // Navigate via Blazor NavLink to keep the authenticated circuit active.
        _browser.ClickNavLink("products");
        _browser.WaitForVisible(By.Id("products-table"));

        _browser.SetInputValue(By.Id("product-name"), "Customer Blocked Item");
        _browser.SetInputValue(By.Id("product-description"), "Customers cannot write to catalog.");
        _browser.SetInputValue(By.Id("product-price"), "19.99");
        _browser.SetInputValue(By.Id("product-stock"), "3");
        _browser.WaitForVisible(By.Id("product-save-btn")).Click();

        var forbiddenAlert = _browser.WaitForVisible(By.Id("products-error"));
        Assert.Contains("Admin role is required to create, update, or delete products.", forbiddenAlert.Text);

        _browser.CaptureScreenshot("05b_customer_forbidden_403");
    }

    [Fact]
    public void TC06_AdminFlow_SignInVerifySessionAndInspectJwtToken()
    {
        SignInAsAdmin();

        _browser.WaitForVisible(By.Id("verify-profile-btn")).Click();
        var verifiedAlert = _browser.WaitForVisible(By.Id("verified-profile-alert"));
        Assert.Contains("admin@ecommerce.local", verifiedAlert.Text);
        Assert.Contains("role: Admin", verifiedAlert.Text);

        var tokenDetails = _browser.WaitForVisible(By.CssSelector("#jwt-token-details summary"));
        tokenDetails.Click();

        var tokenValue = _browser.WaitForVisible(By.Id("jwt-token-value"));
        var segments = tokenValue.Text.Trim().Split('.');
        Assert.Equal(3, segments.Length);

        _browser.CaptureScreenshot("06_admin_signed_in_jwt");
    }

    [Fact]
    public void TC07_AdminFlow_ProductCrudLifecycle_CreateUpdateAndDelete()
    {
        var originalName = $"USB-C Hub {Guid.NewGuid().ToString("N")[..6]}";
        var updatedName = $"{originalName} Pro";

        SignInAsAdmin();
        _browser.ClickNavLink("products");
        _browser.WaitForVisible(By.Id("products-table"));

        // 1. Create
        _browser.SetInputValue(By.Id("product-name"), originalName);
        _browser.SetInputValue(By.Id("product-description"), "7-in-1 aluminum USB-C hub.");
        _browser.SetInputValue(By.Id("product-price"), "59.99");
        _browser.SetInputValue(By.Id("product-stock"), "15");
        _browser.SelectByText(By.Id("product-category"), "Electronics");
        _browser.WaitForVisible(By.Id("product-save-btn")).Click();

        var createdMessage = _browser.WaitForVisible(By.Id("products-message"));
        Assert.Contains("Product created.", createdMessage.Text);
        _browser.CreateWait().Until(d => d.FindElement(By.Id("products-table")).Text.Contains(originalName));
        _browser.CaptureScreenshot("07a_product_created");

        // 2. Edit & Update
        var targetRow = FindProductRow(originalName);
        targetRow.FindElement(By.XPath(".//button[normalize-space()='Edit']")).Click();

        _browser.CreateWait().Until(d => d.FindElement(By.Id("product-save-btn")).Text.Trim() == "Update");
        _browser.SetInputValue(By.Id("product-name"), updatedName);
        _browser.SetInputValue(By.Id("product-price"), "74.50");
        _browser.SetInputValue(By.Id("product-stock"), "22");
        _browser.WaitForVisible(By.Id("product-save-btn")).Click();

        var updatedMessage = _browser.WaitForVisible(By.Id("products-message"));
        Assert.Contains("Product updated.", updatedMessage.Text);
        _browser.CreateWait().Until(d =>
        {
            var text = d.FindElement(By.Id("products-table")).Text;
            return text.Contains(updatedName) && text.Contains("22");
        });
        _browser.CaptureScreenshot("07b_product_updated");

        // 3. Delete
        var updatedRow = FindProductRow(updatedName);
        updatedRow.FindElement(By.XPath(".//button[normalize-space()='Delete']")).Click();

        var deletedMessage = _browser.WaitForVisible(By.Id("products-message"));
        Assert.Contains("Product deleted.", deletedMessage.Text);
        _browser.CreateWait().Until(d => !d.FindElement(By.Id("products-table")).Text.Contains(updatedName));
        _browser.CaptureScreenshot("07c_product_deleted");
    }

    [Fact]
    public void TC08_AccountPage_SignOut_ClearsAuthenticatedSession()
    {
        SignInAsAdmin();

        _browser.WaitForVisible(By.Id("sign-out-btn")).Click();

        var signedOutMessage = _browser.WaitForVisible(By.Id("account-message"));
        Assert.Contains("Signed out.", signedOutMessage.Text);
        _browser.WaitForVisible(By.Id("login-btn"));

        var navAccount = _browser.WaitForVisible(By.CssSelector("nav a[href='account']"));
        Assert.Equal("Account", navAccount.Text.Trim());

        _browser.CaptureScreenshot("08_signed_out");
    }

    private void SignInAsAdmin()
    {
        _browser.OpenFreshSession("/account");
        _browser.SetInputValue(By.Id("login-email"), "admin@ecommerce.local");
        _browser.SetInputValue(By.Id("login-password"), "Admin123!");
        _browser.WaitForVisible(By.Id("login-btn")).Click();

        var roleBadge = _browser.WaitForVisible(By.Id("session-role"));
        Assert.Equal("Admin", roleBadge.Text.Trim());
    }

    private IWebElement FindProductRow(string productName)
    {
        return _browser.CreateWait().Until(d =>
        {
            var rows = d.FindElements(By.CssSelector("#products-table tbody tr"));
            return rows.FirstOrDefault(r => r.Text.Contains(productName, StringComparison.Ordinal));
        })!;
    }
}
