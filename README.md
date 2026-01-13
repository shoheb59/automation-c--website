# LeadrScore Selenium Automation

This project automates end-to-end DWI case creation flow on the LeadrScore web application using Selenium WebDriver with C# and .NET.

## Project Structure

```
SeleniumAutomation/
├── Framework/
│   ├── WebDriverFactory.cs      # WebDriver initialization and management
│   └── BasePage.cs              # Base class for all page objects with common actions
├── PageObjects/
│   ├── LoginPage.cs             # Login page elements and actions
│   ├── DashboardPage.cs         # Dashboard page elements and actions
│   ├── DWICreateCasePage.cs     # DWI case creation page
│   ├── DefendantPage.cs         # Defendant information page
│   ├── OffensePage.cs           # Offense details page
│   ├── VehicleInformationPage.cs # Vehicle information page
│   ├── FSTsPage.cs              # Field Sobriety Tests page
│   └── ViewFormsPage.cs         # Forms review and submission page
├── Tests/
│   └── LeadrScoreDWIAutomationTest.cs # Main test class with end-to-end test
├── Utilities/
│   └── ReportManager.cs         # Extent Reports integration for test reporting
└── Reports/                     # Generated HTML test reports

```

## Technology Stack

- **Language**: C# (.NET 8.0)
- **WebDriver**: Selenium WebDriver 4.15.0
- **Test Framework**: NUnit 4.1.0
- **Reporting**: ExtentReports 4.1.0
- **Browser**: Chrome

## Prerequisites

- .NET SDK 8.0 or higher
- Visual Studio Code or Visual Studio
- Chrome browser installed
- ChromeDriver (automatically managed by NuGet package)

## Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd SeleniumAutomation
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

## Running Tests

### Run all tests:
```bash
dotnet test
```

### Run specific test:
```bash
dotnet test --filter "TestLeadrScoreDWIEndToEndFlow"
```

### Run with verbose output:
```bash
dotnet test --verbosity detailed
```

## Test Flow

The automation test performs the following steps:

1. **Login** - Authenticate with provided credentials
   - Username: testautomationofficer@yopmail.com
   - Password: Edk(1Q{{g1

2. **Navigate to DWI Create Case** - DWI → Create → Create a new Case using DWI Mode

3. **Create New Case** - Set Defendant DOB to 01/01/2000

4. **Defendant Page Automation**
   - Race: White
   - Sex: Male
   - Hair Color: Brown

5. **Offense Page Automation**
   - Offense Type: DWI
   - County of Offense: Travis
   - Date of Offense: 01/13/2025
   - Time of Offense: 14:30

6. **Vehicle Information Page**
   - Navigate to NCIC Information
   - Type: Motor Vehicle

7. **FSTs Page**
   - Field Sobriety Testing Comments: "Passed all field sobriety tests successfully"

8. **Submit Case** - Click "Send Case For Review" and confirm

9. **Logout** - Logout from the application

## Page Object Model (POM) Design Pattern

This project follows the Page Object Model design pattern which provides:

- **Maintainability** - Changes to page UI only affect the corresponding page object
- **Reusability** - Page methods can be reused across multiple tests
- **Readability** - Test code is clear and focuses on business logic
- **Scalability** - Easy to add new pages and test cases

### Example Page Object Structure:
```csharp
public class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver) : base(driver) { }

    // Locators
    private By usernameField = By.Id("username");
    
    // Methods
    public void EnterUsername(string username)
    {
        SendKeys(usernameField, username);
    }
}
```

## Test Reporting

Test execution reports are automatically generated using ExtentReports:

- **Report Location**: `Reports/ExtentReport_[timestamp].html`
- **Report Contents**:
  - Test execution summary
  - Pass/Fail status
  - Detailed logs for each step
  - Timestamps for each action

Open the generated HTML report in a browser to view detailed test results.

## Framework Features

### BasePage Class
Common functionality available to all page objects:
- `Click(By locator)` - Click on an element
- `SendKeys(By locator, string text)` - Enter text into an element
- `GetText(By locator)` - Retrieve element text
- `SelectDropdownByText(By locator, string text)` - Select dropdown option
- `WaitForElementToBeVisible(By locator)` - Explicit wait for visibility
- `WaitForElementToBeClickable(By locator)` - Explicit wait for clickability
- `ScrollToElement(By locator)` - Scroll to element

### WebDriverFactory
Centralizes WebDriver instantiation and cleanup:
- Creates Chrome WebDriver with optimized options
- Manages browser lifecycle
- Provides clean driver shutdown

## Best Practices Implemented

1. **Explicit Waits** - All elements use explicit waits instead of hard sleeps
2. **Error Handling** - Try-catch blocks with meaningful error messages
3. **Reporting** - Every action is logged in test reports
4. **Code Reusability** - Common functions in base classes
5. **Meaningful Locators** - XPath and CSS selectors with fallback options
6. **Clean Code** - Comments and clear method names

## Git Commit History

```
Initial project setup with base framework
Add page objects for all pages
Add test class with end-to-end test flow
Add Extent Reports integration
Add README and documentation
```

## Troubleshooting

### Issue: ChromeDriver version mismatch
**Solution**: Update ChromeDriver package to match your Chrome browser version

### Issue: Element not found
**Solution**: Check locators in page objects and update XPath/CSS selectors if needed

### Issue: Test timeout
**Solution**: Increase timeout value in BasePage.cs (currently set to 10 seconds)

### Issue: Application not loading
**Solution**: Verify URL is accessible: https://leadrscore.leadrsdev.org/

## Contributing

1. Follow POM design pattern for new pages
2. Add meaningful commit messages
3. Update README if adding new features
4. Ensure all tests pass before committing
5. Generate test reports and verify results

## License

This project is for test automation purposes.

## Contact

For issues or improvements, contact the automation team.
