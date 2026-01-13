using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class OffensePage : BasePage
    {
        public OffensePage(IWebDriver driver) : base(driver) { }

        // Locators
        private By offenseTypeDropdown = By.XPath("//select[@id='offenseType'] | //select[@name='offenseType']");
        private By countyOfOffenseDropdown = By.XPath("//select[@id='county'] | //select[@name='county']");
        private By dateOfOffenseField = By.XPath("//input[@id='dateOfOffense'] | //input[@name='dateOfOffense']");
        private By timeOfOffenseField = By.XPath("//input[@id='timeOfOffense'] | //input[@name='timeOfOffense']");
        private By nextButton = By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'Offense')] | //h1[contains(text(), 'Offense')]");

        // Methods
        public void SelectOffenseType(string offenseType)
        {
            SelectDropdownByText(offenseTypeDropdown, offenseType);
        }

        public void SelectCountyOfOffense(string county)
        {
            SelectDropdownByText(countyOfOffenseDropdown, county);
        }

        public void EnterDateOfOffense(string date)
        {
            SendKeys(dateOfOffenseField, date);
        }

        public void EnterTimeOfOffense(string time)
        {
            SendKeys(timeOfOffenseField, time);
        }

        public void ClickNext()
        {
            Click(nextButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }

        public void AutomateOffenseInfo(string offenseType, string county, string dateOfOffense, string timeOfOffense)
        {
            SelectOffenseType(offenseType);
            SelectCountyOfOffense(county);
            EnterDateOfOffense(dateOfOffense);
            EnterTimeOfOffense(timeOfOffense);
        }
    }
}
