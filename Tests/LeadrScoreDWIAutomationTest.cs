using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Framework;
using SeleniumAutomation.PageObjects;
using SeleniumAutomation.Utilities;

namespace SeleniumAutomation.Tests
{
    [TestFixture]
    public class LeadrScoreDWIAutomationTest
    {
        private IWebDriver driver;
        private ReportManager reportManager;
        private const string BaseURL = "https://leadrscore.leadrsdev.org/";
        private const string Username = "testautomationofficer@yopmail.com";
        private const string Password = "Edk(1Q{{g1";

        [OneTimeSetUp]
        public void SetupReport()
        {
            reportManager = new ReportManager();
            reportManager.CreateReport("LeadrScore DWI Automation Test Report");
        }

        [SetUp]
        public void Setup()
        {
            driver = WebDriverFactory.CreateDriver();
            driver.Navigate().GoToUrl(BaseURL);
            reportManager.LogInfo($"Navigated to {BaseURL}");
        }

        [Test]
        public void TestLeadrScoreDWIEndToEndFlow()
        {
            try
            {
                reportManager.LogInfo("Step 1: Login to the system");
                LoginToSystem();

                reportManager.LogInfo("Step 2: Navigate to DWI → Create → Create a new Case using DWI Mode");
                NavigateToDWICreateCase();

                reportManager.LogInfo("Step 3: Create new case with DOB 01/01/2000");
                CreateNewCase();

                reportManager.LogInfo("Step 4: Navigate to Defendant page and automate Race, Sex and Hair Color");
                AutomateDefendantPage();

                reportManager.LogInfo("Step 5: Navigate to Offense page and automate offense details");
                AutomateOffensePage();

                reportManager.LogInfo("Step 6: Navigate to Vehicle Information page and automate NCIC Type");
                AutomateVehicleInformationPage();

                reportManager.LogInfo("Step 7: Navigate to FSTs page and automate Field Sobriety Testing Comments");
                AutomateFSTsPage();

                reportManager.LogInfo("Step 8: Navigate to View Forms page and click Send Case For Review");
                SubmitCase();

                reportManager.LogInfo("Step 9: Logout from the application");
                LogoutFromSystem();

                reportManager.LogPass("Test completed successfully");
                Assert.Pass("End-to-End test passed successfully");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Test failed with exception: {ex.Message}");
                Assert.Fail($"Test failed: {ex.Message}");
            }
        }

        private void LoginToSystem()
        {
            var loginPage = new LoginPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                if (loginPage.IsLoginPageDisplayed())
                {
                    loginPage.Login(Username, Password);
                    Thread.Sleep(3000);
                    reportManager.LogPass("Login successful");
                }
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Login failed: {ex.Message}");
                throw;
            }
        }

        private void NavigateToDWICreateCase()
        {
            var dashboardPage = new DashboardPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                dashboardPage.NavigateToDWI();
                Thread.Sleep(1000);
                dashboardPage.ClickCreate();
                Thread.Sleep(2000);
                dashboardPage.CreateDWICase();
                Thread.Sleep(2000);
                reportManager.LogPass("Navigated to DWI Create Case page");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Navigation to DWI Create Case failed: {ex.Message}");
                throw;
            }
        }

        private void CreateNewCase()
        {
            var dwiCreateCasePage = new DWICreateCasePage(driver);
            Thread.Sleep(2000);
            
            try
            {
                dwiCreateCasePage.EnterDateOfBirth("01/01/2000");
                Thread.Sleep(1000);
                dwiCreateCasePage.ClickNext();
                Thread.Sleep(2000);
                reportManager.LogPass("Case created with DOB: 01/01/2000");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Case creation failed: {ex.Message}");
                throw;
            }
        }

        private void AutomateDefendantPage()
        {
            var defendantPage = new DefendantPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                defendantPage.AutomateDefendantInfo("White", "Male", "Brown");
                Thread.Sleep(1000);
                defendantPage.ClickNext();
                Thread.Sleep(2000);
                reportManager.LogPass("Defendant information automated: Race=White, Sex=Male, Hair Color=Brown");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Defendant page automation failed: {ex.Message}");
                throw;
            }
        }

        private void AutomateOffensePage()
        {
            var offensePage = new OffensePage(driver);
            Thread.Sleep(2000);
            
            try
            {
                // These values should be adjusted based on the actual dropdown values in the application
                offensePage.AutomateOffenseInfo("DWI", "Travis", "01/13/2025", "14:30");
                Thread.Sleep(1000);
                offensePage.ClickNext();
                Thread.Sleep(2000);
                reportManager.LogPass("Offense information automated");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Offense page automation failed: {ex.Message}");
                throw;
            }
        }

        private void AutomateVehicleInformationPage()
        {
            var vehicleInfoPage = new VehicleInformationPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                vehicleInfoPage.AutomateNCICInformation("Motor Vehicle");
                Thread.Sleep(1000);
                vehicleInfoPage.ClickNext();
                Thread.Sleep(2000);
                reportManager.LogPass("Vehicle Information NCIC Type automated");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Vehicle Information page automation failed: {ex.Message}");
                throw;
            }
        }

        private void AutomateFSTsPage()
        {
            var fstsPage = new FSTsPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                fstsPage.AutomateFSTInfo("Passed all field sobriety tests successfully");
                Thread.Sleep(1000);
                fstsPage.ClickNext();
                Thread.Sleep(2000);
                reportManager.LogPass("FSTs page automated with test comments");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"FSTs page automation failed: {ex.Message}");
                throw;
            }
        }

        private void SubmitCase()
        {
            var viewFormsPage = new ViewFormsPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                viewFormsPage.SendCaseForReview();
                Thread.Sleep(2000);
                reportManager.LogPass("Case submitted for review");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Submit case failed: {ex.Message}");
                throw;
            }
        }

        private void LogoutFromSystem()
        {
            var dashboardPage = new DashboardPage(driver);
            Thread.Sleep(2000);
            
            try
            {
                dashboardPage.Logout();
                Thread.Sleep(2000);
                reportManager.LogPass("Logout successful");
            }
            catch (Exception ex)
            {
                reportManager.LogFail($"Logout failed: {ex.Message}");
                throw;
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                WebDriverFactory.QuitDriver(driver);
                reportManager.LogInfo("Driver closed");
            }
        }

        [OneTimeTearDown]
        public void FinalizeReport()
        {
            if (reportManager != null)
            {
                reportManager.FlushReport();
            }
        }
    }
}
