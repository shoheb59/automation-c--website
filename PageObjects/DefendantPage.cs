using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class DefendantPage : BasePage
    {
        public DefendantPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By raceDropdown = By.XPath("//select[@id='race'] | //select[@name='race']");
        private By sexDropdown = By.XPath("//select[@id='sex'] | //select[@name='sex']");
        private By hairColorDropdown = By.XPath("//select[@id='hairColor'] | //select[@name='hairColor']");
        private By nextButton = By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'Defendant')] | //h1[contains(text(), 'Defendant')]");

        // Methods
        public void SelectRace(string race)
        {
            SelectDropdownByText(raceDropdown, race);
        }

        public void SelectSex(string sex)
        {
            SelectDropdownByText(sexDropdown, sex);
        }

        public void SelectHairColor(string hairColor)
        {
            SelectDropdownByText(hairColorDropdown, hairColor);
        }

        public void ClickNext()
        {
            Click(nextButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }

        public void AutomateDefendantInfo(string race, string sex, string hairColor)
        {
            SelectRace(race);
            SelectSex(sex);
            SelectHairColor(hairColor);
        }
    }
}
