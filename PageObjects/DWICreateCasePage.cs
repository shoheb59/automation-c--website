using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class DWICreateCasePage : BasePage
    {
        public DWICreateCasePage(IWebDriver driver) : base(driver) { }

        // Locators
        private By dobField = By.XPath("//input[@placeholder='MM/DD/YYYY' or @name='dob']");
        private By nextButton = By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'DWI')] | //h1[contains(text(), 'Case')]");

        // Methods
        public void EnterDateOfBirth(string dob)
        {
            SendKeys(dobField, dob);
        }

        public void ClickNext()
        {
            Click(nextButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }
    }
}
