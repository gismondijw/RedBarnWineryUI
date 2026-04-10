using OpenQA.Selenium;

namespace RedBarnWineryUI.Pages
{
    public class HomePage : BasePage
    {
        private const string PageUrl = "https://joegismondi.com/red-barn-winery/";

        public HomePage(IWebDriver driver) : base(driver)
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
        //home page
        public By HomeSectionTitle => By.XPath("//h1[contains(text(),'Welcome to Red Barn Winery')]");
        public By MakeAReservationButton => By.Id("make-reservation-button");

        //about page
        public By AboutSectionTitle => By.XPath("//h2[contains(text(),'Our Story')]");

        //services page
        public By ServicesSectionTitle => By.XPath("//h2[contains(text(),'What We Offer')]");

        //events page
        public By EventsSectionTitle => By.XPath("//h2[contains(text(),'Events & Entertainment')]");

        //gallery page
        public By GallerySectionTitle => By.XPath("//h2[contains(text(),'Photo Gallery')]");
        public By GallerySectionImageOne => By.CssSelector("[alt='Historic Barn Exterior']");
        public By GallerySectionImageTwo => By.CssSelector("[alt='Hand Hewn Beams']");
        public By GallerySectionImageThree => By.CssSelector("[alt='Wine Tasting Area']");
        public By GallerySectionImageFour => By.CssSelector("[alt='Outdoor Patio']");
        public By GallerySectionImageFive => By.CssSelector("[alt='Covered Porch']");
        public By GallerySectionCarouselRight => By.Id("carouselNext");
        public By GallerySectionCarouselLeft => By.Id("carouselPrev");

        //menu page
        public By MenusSectionTitle => By.XPath("//h1[contains(text(),'Our Menus')]");

        //reservations page
        public By ReservationsSectionTitle => By.XPath("//h2[contains(text(),'Make a Reservation')]");
        public By BookYourTableButton => By.Id("book-table-button");

        // Navigate to the page
        public void GoToPage()
        {
            _driver.Navigate().GoToUrl(PageUrl);
        }

        public void ClickHome()
        {
            WaitForClickable(HomeLink).Click();
        }
        public void ClickAbout()
        {
            WaitForClickable(AboutLink).Click();
        }
        public void ClickServices()
        {
            WaitForClickable(ServicesLink).Click();
        }
        public void ClickEvents()
        {
            WaitForClickable(EventsLink).Click();
        }
        public void ClickGallery()
        {
            WaitForClickable(GalleryLink).Click();
        }
        public MenusPage ClickMenus()
        {
            WaitForClickable(MenusLink).Click();
            var menusPage = new MenusPage(_driver);
            return menusPage;
        }

        public ReservationsPage ClickReservations()
        {
            WaitForClickable(ReservationsLink).Click();
            return new ReservationsPage(_driver);
        }
        public ReservationsPage ClickBookYourTableButton()
        {
            WaitForClickable(BookYourTableButton).Click();
            return new ReservationsPage(_driver);
        }
    }

}
