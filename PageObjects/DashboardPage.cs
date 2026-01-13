using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class DashboardPage : BasePage
    {
        public DashboardPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By dwiMenu = By.XPath("//a[contains(text(), 'DWI')] | //button[contains(text(), 'DWI')]");
        private By createOption = By.XPath("//a[contains(text(), 'Create')] | //button[contains(text(), 'Create')]");
        private By dwiCreateCase = By.XPath("//a[contains(text(), 'Create a new Case using DWI Mode')] | //button[contains(text(), 'DWI Mode')]");
        private By userProfileMenu = By.XPath("//button[contains(text(), 'Profile')] | //div[@class='user-profile']");
        private By logoutButton = By.XPath("//a[contains(text(), 'Logout')] | //button[contains(text(), 'Logout')]");

        // Methods
        public void NavigateToDWI()
        {
            Click(dwiMenu);
        }

        public void ClickCreate()
        {
            Click(createOption);
        }

        public void CreateDWICase()
        {
            Click(dwiCreateCase);
        }

        public void ClickUserProfile()
        {
            Click(userProfileMenu);
        }

        public void Logout()
        {
            ClickUserProfile();
            Click(logoutButton);
        }
    }
}
