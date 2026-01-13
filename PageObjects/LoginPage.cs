using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By usernameField = By.Id("username");
        private By passwordField = By.Id("password");
        private By loginButton = By.XPath("//button[contains(text(), 'Login') or contains(text(), 'Sign In')]");
        private By pageTitle = By.XPath("//h1[contains(text(), 'Login')]");

        // Methods
        public void EnterUsername(string username)
        {
            SendKeys(usernameField, username);
        }

        public void EnterPassword(string password)
        {
            SendKeys(passwordField, password);
        }

        public void ClickLoginButton()
        {
            Click(loginButton);
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLoginButton();
        }

        public bool IsLoginPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }
    }
}
