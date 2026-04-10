using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using RedBarnWineryUI.Pages;

namespace RedBarnWineryUI
{
    public class MenuPageTests
    {
        private IWebDriver _driver;
        private HomePage _wineryPage;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _wineryPage = new HomePage(_driver);

        }
        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }

        [Test]
        public void FoodMenuPageElementsAreVisible()
        {
            _wineryPage.GoToPage();
            var menuPage = _wineryPage.ClickMenus();
            Assert.That(menuPage.IsElementVisible(menuPage.MenusSectionTitle), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.FoodMenuButton), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.DrinkMenuButton), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.FoodMenuTitle), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.AppetizersSection), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.MainCourseSection), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.DessertsSection), Is.True);
        }
        [Test]
        public void DrinkMenuPageElementsAreVisible()
        {
            _wineryPage.GoToPage();
            var menuPage = _wineryPage.ClickMenus();
            Assert.That(menuPage.IsElementVisible(menuPage.MenusSectionTitle), Is.True);
            menuPage.WaitForClickable(menuPage.DrinkMenuButton).Click();
            Assert.That(menuPage.IsElementVisible(menuPage.DrinkMenuButton), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.FoodMenuButton), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.DrinkMenuTitle), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.OurWinesSection), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.BeerAndSpiritsSection), Is.True);
            Assert.That(menuPage.IsElementVisible(menuPage.NonAlcoholicSection), Is.True);
        }
    }
}
