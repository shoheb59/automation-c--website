using OpenQA.Selenium;
using SeleniumAutomation.Framework;

namespace SeleniumAutomation.PageObjects
{
    public class VehicleInformationPage : BasePage
    {
        public VehicleInformationPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By ncicTab = By.XPath("//a[contains(text(), 'NCIC')] | //button[contains(text(), 'NCIC')]");
        private By vehicleTypeDropdown = By.XPath("//select[@id='type'] | //select[@name='type']");
        private By nextButton = By.XPath("//button[contains(text(), 'Next') or contains(text(), 'Continue')]");
        private By pageTitle = By.XPath("//h2[contains(text(), 'Vehicle')] | //h1[contains(text(), 'Vehicle')]");

        // Methods
        public void ClickNCICTab()
        {
            Click(ncicTab);
        }

        public void SelectVehicleType(string type)
        {
            SelectDropdownByText(vehicleTypeDropdown, type);
        }

        public void ClickNext()
        {
            Click(nextButton);
        }

        public bool IsPageDisplayed()
        {
            return IsElementDisplayed(pageTitle);
        }

        public void AutomateNCICInformation(string vehicleType)
        {
            ClickNCICTab();
            SelectVehicleType(vehicleType);
        }
    }
}
