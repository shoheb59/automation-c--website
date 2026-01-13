using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Framework
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        private const int TIMEOUT = 10;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TIMEOUT));
        }

        protected void Click(By locator)
        {
            WaitForElementToBeClickable(locator).Click();
        }

        protected void SendKeys(By locator, string text)
        {
            WaitForElementToBeVisible(locator).SendKeys(text);
        }

        protected string GetText(By locator)
        {
            return WaitForElementToBeVisible(locator).Text;
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return WaitForElementToBeVisible(locator).Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected IWebElement WaitForElementToBeVisible(By locator)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.VisibilityOfElementLocated(locator));
        }

        protected IWebElement WaitForElementToBeClickable(By locator)
        {
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(locator));
        }

        protected void SelectDropdownByText(By locator, string text)
        {
            var element = WaitForElementToBeVisible(locator);
            var selectElement = new SelectElement(element);
            selectElement.SelectByText(text);
        }

        protected void SelectDropdownByValue(By locator, string value)
        {
            var element = WaitForElementToBeVisible(locator);
            var selectElement = new SelectElement(element);
            selectElement.SelectByValue(value);
        }

        protected string GetSelectedDropdownText(By locator)
        {
            var element = WaitForElementToBeVisible(locator);
            var selectElement = new SelectElement(element);
            return selectElement.SelectedOption.Text;
        }

        protected void ClearAndSendKeys(By locator, string text)
        {
            var element = WaitForElementToBeVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected void WaitForElementToDisappear(By locator)
        {
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementLocated(locator));
        }

        protected void ScrollToElement(By locator)
        {
            var element = WaitForElementToBeVisible(locator);
            ((OpenQA.Selenium.IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }
    }
}
