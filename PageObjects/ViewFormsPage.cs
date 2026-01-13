using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class ViewFormsPage : BasePage
    {
        public ViewFormsPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By sendCaseForReviewButton = By.XPath("//button[contains(text(), 'Send Case For Review')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'Forms')] | //h1[contains(text(), 'View Forms')]");
        private By confirmButton = By.XPath("//button[contains(text(), 'Confirm') or contains(text(), 'Yes') or contains(text(), 'Submit')]");

        // Methods
        public void ClickSendCaseForReview()
        {
            Click(sendCaseForReviewButton);
        }

        public void ConfirmSubmission()
        {
            Click(confirmButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }

        public void SendCaseForReview()
        {
            ClickSendCaseForReview();
            Thread.Sleep(1000); // Wait for confirmation dialog
            ConfirmSubmission();
        }
    }
}
