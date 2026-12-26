using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Ecommerce.UiTests.Infrastructure;

public sealed class WebDriverFixture : IDisposable
{
    public IWebDriver Driver { get; }
    public string WebUrl { get; }
    public string ApiUrl { get; }
    public string? ScreenshotDir { get; }

    public WebDriverFixture()
    {
        WebUrl = (Environment.GetEnvironmentVariable("ECOMMERCE_WEB_URL") ?? "http://localhost:5099").TrimEnd('/');
        ApiUrl = (Environment.GetEnvironmentVariable("ECOMMERCE_API_URL") ?? "http://localhost:5088").TrimEnd('/');
        ScreenshotDir = Environment.GetEnvironmentVariable("TEST_SCREENSHOT_DIR");

        if (!string.IsNullOrWhiteSpace(ScreenshotDir))
        {
            Directory.CreateDirectory(ScreenshotDir);
        }

        var headless = !string.Equals(
            Environment.GetEnvironmentVariable("TEST_HEADLESS"),
            "false",
            StringComparison.OrdinalIgnoreCase);

        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--window-size=1400,1050");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
    }

    public WebDriverWait CreateWait(int seconds = 15)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(seconds));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        return wait;
    }

    public void OpenFreshSession(string relativePath = "/")
    {
        var path = relativePath.StartsWith('/') ? relativePath : "/" + relativePath;
        Driver.Navigate().GoToUrl(WebUrl + path);

        CreateWait().Until(d =>
            ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete"
            && ((IJavaScriptExecutor)d).ExecuteScript("return typeof window.Blazor !== 'undefined'") is true);

        // Allow Interactive Server SignalR circuit handshake to finish after initial SSR HTML.
        Thread.Sleep(800);
    }

    public IWebElement WaitForVisible(By locator, int seconds = 15)
    {
        return CreateWait(seconds).Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }

    public void SetInputValue(By locator, string value)
    {
        var element = WaitForVisible(locator);
        element.Click();
        element.Clear();
        element.SendKeys(value);
        element.SendKeys(Keys.Tab);
    }

    public void SelectByText(By locator, string optionText)
    {
        var element = WaitForVisible(locator);
        var select = new SelectElement(element);
        select.SelectByText(optionText);
    }

    public void ClickNavLink(string href)
    {
        var link = WaitForVisible(By.CssSelector($"nav a[href='{href}']"));
        link.Click();
    }

    public void CaptureScreenshot(string name)
    {
        if (string.IsNullOrWhiteSpace(ScreenshotDir))
        {
            return;
        }

        var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
        var filePath = Path.Combine(ScreenshotDir, $"{name}.png");
        screenshot.SaveAsFile(filePath);
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }
}
