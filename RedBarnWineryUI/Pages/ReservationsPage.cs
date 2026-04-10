using OpenQA.Selenium;

namespace RedBarnWineryUI.Pages
{
    public class ReservationsPage : BasePage
    {
        private const string PageUrl = "https://joegismondi.com/red-barn-winery/reservations";

        public ReservationsPage(IWebDriver driver) : base(driver)
        {
            WaitForPageLoad();
        }

        //nav links
        public By AboutLink => By.LinkText("About");
        public By ServicesLink => By.LinkText("Services");
        public By EventsLink => By.LinkText("Events");
        public By GalleryLink => By.LinkText("Gallery");
        public By MenusLink => By.LinkText("Menus");
        public By ReservationsLink => By.LinkText("Reservations");

        //reservation page
        public By ReservationsSectionTitle => By.XPath("//h1[contains(text(),'Make a Reservation')]");
        public By ReservationsInformation => By.XPath("//h2[contains(text(),'Reservation Information')]");
        public By ReservationsHoursOfOperationCard => By.Id("hours-of-operation-card");
        public By ReservationsReservationPolicyCard => By.Id("reservation-policy-card");
        public By ReservationsContactCard => By.Id("contact-card");

        //book your table form
        public By ReservationsBookYourTableForm => By.XPath("//h2[contains(text(),'Book Your Table')]");
        public By ReservationsFullNameInputBox => By.Id("full-name");
        public By ReservationsEmailInputBox => By.Id("email-address");
        public By ReservationsPhoneNumberInputBox => By.Id("phone-number");
        public By ReservationsGuestsInputBox => By.Id("number-of-guests");
        public By ReservationsPreferredDateInputBox => By.Id("preferred-date");
        public By ReservationsPreferredTimeInputBox => By.Name("preferred-time");
        public By ReservationsOccasionsDropdown => By.Id("occasion");
        public By ReservationsSpecialRequestsInputBox => By.Id("special-requests");
        public By ReservationsSubscribeCheckbox => By.ClassName("checkmark");
        public By ReservationsSubmitReservation => By.ClassName("submit-btn");
        public string ReservationsErrorMessage => _driver.FindElement(By.ClassName("error-message")).Text;
        public By ReservationsSuccessMessage => By.ClassName("notification-content");


        //What to Expect Section
        public By ReservationsWhatToExpect => By.XPath("//h2[contains(text(),'What to Expect')]");
        public By ReservationsDiningExperienceCard => By.Id("dining-experience-card");
        public By ReservationsWineSelectionCard => By.Id("wine-selection-card");
        public By ReservationsLiveEntertainmentCard => By.Id("live-entertainment-card");
        public By ReservationsHistoricSettingCard => By.Id("historic-setting-card");

        // Navigate to the page
        public void GoToPage()
        {
            _driver.Navigate().GoToUrl(PageUrl);
        }

        public void ClickReservations()
        {
            WaitForClickable(ReservationsLink).Click();
        }
        public void SelectTime(int time)
        {
            SelectDropdownByIndex(ReservationsPreferredTimeInputBox, time);
        }
        public void SelectOccasion(string occasion)
        {
            SelectDropdownByText(ReservationsOccasionsDropdown, occasion);
        }
    }

}
