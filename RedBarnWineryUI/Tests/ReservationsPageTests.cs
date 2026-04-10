using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using RedBarnWineryUI.Pages;

namespace RedBarnWineryUI
{
    public class ReservationsPageTests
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
        public void ReservationPageElementsAreVisible()
        {
            _wineryPage.GoToPage();
            var reservationPage = _wineryPage.ClickReservations();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsInformation), Is.True);
            wait.Until(driver => reservationPage.IsElementVisible(reservationPage.ReservationsHoursOfOperationCard));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsReservationPolicyCard), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsContactCard), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsBookYourTableForm), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsFullNameInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsEmailInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsPhoneNumberInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsGuestsInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsPreferredDateInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsPreferredTimeInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsOccasionsDropdown), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSpecialRequestsInputBox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSubscribeCheckbox), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSubmitReservation), Is.True);
            //What to Expect section
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsWhatToExpect), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsDiningExperienceCard), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsWineSelectionCard), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsLiveEntertainmentCard), Is.True);
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsHistoricSettingCard), Is.True);
        }
        [Test]
        public void ReservationRequiredFields()
        {
            _wineryPage.GoToPage();
            var reservationPage = _wineryPage.ClickReservations();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);
            wait.Until(driver => reservationPage.IsElementVisible(reservationPage.ReservationsHoursOfOperationCard));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsFullNameInputBox), Is.True);          

            var fields = new Dictionary<string, By>
                {
                    { "Full Name", By.Id("full-name") },
                    { "Email", By.Id("email-address") },
                    { "Phone Number", By.Id("phone-number") },
                    { "Number of Guests", By.Id("number-of-guests")},
                    { "Preferred Date", By.Id("preferred-date")},
                    { "Preferred Time", By.Name("preferred-time")},
                };

            foreach (var field in fields)
            {
                var element = _driver.FindElement(field.Value);

                bool isRequired = element.GetAttribute("required") != null;

                Assert.That(isRequired, Is.True, $"{field.Key} is not required.");
            }
        }
        [Test]
        public void ReservationErrorMessage()
        {
            _wineryPage.GoToPage();
            var reservationPage = _wineryPage.ClickReservations();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);
            wait.Until(driver => reservationPage.IsElementVisible(reservationPage.ReservationsHoursOfOperationCard));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsFullNameInputBox), Is.True);
            reservationPage.WaitForClickable(reservationPage.ReservationsSubmitReservation).Click();
            reservationPage.WaitForClickable(reservationPage.ReservationsPhoneNumberInputBox).Click();
            Assert.That(reservationPage.ReservationsErrorMessage, Is.EqualTo("Name is required"));          
        }
        [Test]
        public void SubmitReservation()
        {
            _wineryPage.GoToPage();
            var reservationPage = _wineryPage.ClickReservations();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSectionTitle), Is.True);
            wait.Until(driver => reservationPage.IsElementVisible(reservationPage.ReservationsHoursOfOperationCard));
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsFullNameInputBox), Is.True);
            _driver.FindElement(reservationPage.ReservationsFullNameInputBox).SendKeys("Test");
            _driver.FindElement(reservationPage.ReservationsEmailInputBox).SendKeys("test@test.com");
            _driver.FindElement(reservationPage.ReservationsPhoneNumberInputBox).SendKeys("4128675309");
            _driver.FindElement(reservationPage.ReservationsGuestsInputBox).SendKeys("2");
            _driver.FindElement(reservationPage.ReservationsPreferredDateInputBox).SendKeys("01012030");
            reservationPage.SelectTime(1);
            reservationPage.SelectOccasion("Other");
            _driver.FindElement(reservationPage.ReservationsSpecialRequestsInputBox).SendKeys("test");
            reservationPage.WaitForClickable(reservationPage.ReservationsSubscribeCheckbox).Click();
            reservationPage.WaitForClickable(reservationPage.ReservationsSubmitReservation).Click();
            Assert.That(reservationPage.IsElementVisible(reservationPage.ReservationsSuccessMessage), Is.True);
        }
    }
}
