using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class FSTsPage : BasePage
    {
        public FSTsPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By fstCommentsField = By.XPath("//textarea[@id='fstComments'] | //textarea[@name='fstComments']");
        private By nextButton = By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'FST')] | //h1[contains(text(), 'Field Sobriety')]");

        // Methods
        public void EnterFSTComments(string comments)
        {
            SendKeys(fstCommentsField, comments);
        }

        public void ClickNext()
        {
            Click(nextButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }

        public void AutomateFSTInfo(string comments)
        {
            EnterFSTComments(comments);
        }
    }
}
