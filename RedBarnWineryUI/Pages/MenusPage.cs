using OpenQA.Selenium;

namespace RedBarnWineryUI.Pages
{
    public class MenusPage : BasePage
    {
        private const string PageUrl = "https://joegismondi.com/red-barn-winery/menus/";

        public MenusPage(IWebDriver driver) : base(driver)
        {
            WaitForPageLoad();
        }
        //nav links
        public By HomeLink => By.XPath("//img[@alt='Red Barn Winery Logo']");
        public By AboutLink => By.LinkText("About");
        public By ServicesLink => By.LinkText("Services");
        public By EventsLink => By.LinkText("Events");
        public By GalleryLink => By.LinkText("Gallery");
        public By MenusLink => By.LinkText("Menus");
        public By ReservationsLink => By.LinkText("Reservations");

        //menus page
        public By MenusSectionTitle => By.XPath("//h1[contains(text(),'Our Menus')]");
        public By FoodMenuButton => By.CssSelector("[data-target='food-menu']");
        public By DrinkMenuButton => By.CssSelector("[data-target='drink-menu']");

        //food menu
        public By FoodMenuTitle => By.XPath("//h2[contains(text(),'Food Menu')]");
        public By AppetizersSection => By.Id("appetizers-menu");
        public By MainCourseSection => By.Id("main-course-menu");
        public By DessertsSection => By.Id("desserts-menu");

        //drink menu
        public By DrinkMenuTitle => By.XPath("//h2[contains(text(),'Drink Menu')]");
        public By OurWinesSection => By.Id("wine-menu");
        public By BeerAndSpiritsSection => By.Id("beer-menu");
        public By NonAlcoholicSection => By.Id("non-alcoholic-menu");

        // Navigate to the page
        public void GoToPage()
        {
            _driver.Navigate().GoToUrl(PageUrl);
        }
        public void ClickMenus()
        {
            WaitForClickable(MenusLink).Click();
        }
    }

}
