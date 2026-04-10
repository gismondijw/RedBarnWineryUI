using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

public abstract class BasePage
{
    protected readonly IWebDriver _driver;
    protected readonly WebDriverWait _wait;

    protected BasePage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public virtual void WaitForPageLoad()
    {
        _wait.Until(d =>
            ((IJavaScriptExecutor)d)
                .ExecuteScript("return document.readyState") is string state
            && state == "complete"
        );
    }
    protected void WaitForUrlContains(string partialUrl)
    {
        _wait.Until(d => d.Url.Contains(partialUrl));
    }
    protected IWebElement WaitForElement(By locator)
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public IWebElement WaitForClickable(By locator)
    {
        return _wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }
    public bool IsElementVisible(By locator)
    {
        try
        {
            return WaitForElement(locator).Displayed;
        }
        catch
        {
            return false;
        }
    }
    public IWebElement Find(By locator)
    {
        return _wait.Until(d => d.FindElement(locator));
    }
    public IWebElement FindAndScroll(By locator)
    {
        var element = Find(locator);
        ScrollIntoViewIfNeeded(element);
        return element;
    }
    public void ScrollIntoViewIfNeeded(IWebElement element)
    {
        IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;

        js.ExecuteScript(@"
            var rect = arguments[0].getBoundingClientRect();
            if (rect.top < 0 || rect.bottom > window.innerHeight) {
                arguments[0].scrollIntoView({ block: 'center', inline: 'nearest' });
            }
        ", element);
    }
    public static void AssertFieldsAreRequired(IWebDriver driver, List<By> fieldLocators, By submitButtonLocator, By errorLocator)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        foreach (var locator in fieldLocators)
        {
            var field = driver.FindElement(locator);
            bool hasRequired = field.GetAttribute("required") != null;
            Assert.That(hasRequired, Is.True, $"Field {locator} is not marked as required.");

            field.Clear();
        }

        driver.FindElement(submitButtonLocator).Click();

        var errorElement = wait.Until(d => d.FindElement(errorLocator));
        Assert.That(errorElement.Displayed, Is.True);
    }
    public void SelectDropdownByText(By locator, string text)
    {
        var dropdownElement = _driver.FindElement(locator);
        var select = new SelectElement(dropdownElement);
        select.SelectByText(text);
    }
    public void SelectDropdownByValue(By locator, string value)
    {
        var dropdownElement =_driver.FindElement(locator);
        var select = new SelectElement(dropdownElement);
        select.SelectByValue(value);
    }
    public void SelectDropdownByIndex(By locator, int index)
    {
        var dropdownElement = _driver.FindElement(locator);
        var select = new SelectElement(dropdownElement);
        select.SelectByIndex(index);
    }
}