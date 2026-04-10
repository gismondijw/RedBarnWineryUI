using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using RedBarnWineryUI.Pages;

namespace RedBarnWineryUI
{
    public class HomePageTests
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
        public void NavLinksElementsAreVisible()
        {
            _wineryPage.GoToPage();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.HomeLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.AboutLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ServicesLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.EventsLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GalleryLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.MenusLink), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ReservationsLink), Is.True);
        }
        [Test]
        public void NavLinksElementsAreClickable()
        {
            _wineryPage.GoToPage();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ServicesLink), Is.True);
            _wineryPage.ClickServices();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ServicesSectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.EventsLink), Is.True);
            _wineryPage.ClickEvents();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.EventsSectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GalleryLink), Is.True);
            _wineryPage.ClickGallery();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.MenusLink), Is.True);
            _wineryPage.ClickMenus();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.MenusSectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ReservationsLink), Is.True);
            var reservationPage = _wineryPage.ClickReservations();
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.AboutLink), Is.True);
            _wineryPage.ClickAbout();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.AboutSectionTitle), Is.True);

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.HomeLink), Is.True);
            _wineryPage.ClickAbout();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.HomeSectionTitle), Is.True);
        }
        [Test]
        public void PhotoGallerySectionElements()
        {
            _wineryPage.GoToPage();

            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GalleryLink), Is.True);
            _wineryPage.ClickGallery();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionTitle), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageOne), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageTwo), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageThree), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFour), Is.False);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFive), Is.False);
            _wineryPage.WaitForClickable(_wineryPage.GallerySectionCarouselRight).Click();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => _wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFour));
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFour), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFive), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageOne ), Is.False);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageTwo), Is.False);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageThree), Is.False);
            _wineryPage.WaitForClickable(_wineryPage.GallerySectionCarouselLeft).Click();
            wait.Until(driver => _wineryPage.IsElementVisible(_wineryPage.GallerySectionImageOne));
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionTitle), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageOne), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageTwo), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageThree), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFour), Is.False);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.GallerySectionImageFive), Is.False);
        }
        [Test]
        public void HomePageMakeAReservation()
        {
            _wineryPage.GoToPage();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.MakeAReservationButton), Is.True);
            _wineryPage.WaitForClickable(_wineryPage.MakeAReservationButton).Click();
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.ReservationsSectionTitle), Is.True);
            Assert.That(_wineryPage.IsElementVisible(_wineryPage.BookYourTableButton), Is.True);
            var reservationPage = _wineryPage.ClickBookYourTableButton();
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);
        }
    }
}
