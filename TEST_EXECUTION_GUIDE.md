# Test Execution Guide

This guide explains how to run the LeadrScore Selenium automation tests in headed mode (visible browser).

## Prerequisites

1. **Install .NET 8.0 SDK**
   - Download from: https://dotnet.microsoft.com/download
   - Choose .NET 8.0 LTS
   - Verify installation: `dotnet --version`

2. **Chrome Browser**
   - Ensure Chrome is installed on your system
   - The project uses ChromeDriver which is automatically managed

3. **Internet Connection**
   - Required for accessing https://leadrscore.leadrsdev.org/

## Running Tests

### Option 1: Using PowerShell Script (Recommended)

```powershell
# Navigate to project directory
cd d:\C#\auotmation-c#\SeleniumAutomation

# Run the test script
.\RunTests.ps1
```

### Option 2: Using Batch Script

```cmd
# Navigate to project directory
cd d:\C#\auotmation-c#\SeleniumAutomation

# Run the batch file
RunTests.bat
```

### Option 3: Manual Command Line

```bash
# Navigate to project directory
cd d:\C#\auotmation-c#\SeleniumAutomation

# Restore packages
dotnet restore

# Build project
dotnet build

# Run tests (headed mode - browser will be visible)
dotnet test --verbosity detailed
```

## What Happens During Test Execution

1. **Browser Launch**: Chrome browser opens and navigates to https://leadrscore.leadrsdev.org/
2. **Login**: Enters credentials (testautomationofficer@yopmail.com / Edk(1Q{{g1)
3. **Case Creation**: Creates a DWI case with DOB 01/01/2000
4. **Form Filling**: Populates all required fields across multiple pages:
   - Defendant info (Race, Sex, Hair Color)
   - Offense details (Type, County, Date, Time)
   - Vehicle info (NCIC Type)
   - FST comments
5. **Submission**: Sends case for review
6. **Logout**: Logs out from the system
7. **Report**: Generates HTML test report

## Expected Test Execution Time

- Total execution time: ~5-10 minutes
- This includes all waits and page transitions

## Test Output

### Console Output
The console will display:
```
LeadrScore Selenium Automation Test Run
========================================

[INFO] Building project...
[INFO] Running tests in HEADED mode...
[INFO] Chrome browser window will be VISIBLE during test execution

... test execution logs ...

[SUCCESS] All tests passed!

[INFO] Test report location: Reports/ExtentReport_2025-01-13_14-30-45.html
```

### HTML Report
- **Location**: `Reports/ExtentReport_[timestamp].html`
- **Contains**:
  - Test execution summary
  - Pass/Fail status
  - Detailed step-by-step logs
  - Timestamps for each action
  - Browser and platform information

## Troubleshooting

### Issue: ".NET SDK not found"
**Solution**: 
- Install .NET 8.0 from https://dotnet.microsoft.com/download
- Add to system PATH if needed
- Restart terminal/PowerShell after installation

### Issue: "Chrome browser not found"
**Solution**:
- Install Google Chrome from https://www.google.com/chrome/
- Ensure ChromeDriver version matches Chrome version
- The project automatically manages ChromeDriver via NuGet

### Issue: "Element not found" errors
**Solution**:
- Wait for the page to fully load (there are explicit waits)
- Check if the application URL is accessible
- Verify login credentials are correct
- Check if locators need updating for any UI changes

### Issue: "Connection timeout"
**Solution**:
- Verify internet connection
- Check if https://leadrscore.leadrsdev.org/ is accessible
- Increase timeout values in Framework/BasePage.cs if needed

### Issue: "Test fails at login"
**Solution**:
- Verify credentials in the test class
- Check if the application is running and accessible
- Ensure no other login issues on the application side

## Advanced Options

### Run Specific Test
```bash
dotnet test --filter "TestLeadrScoreDWIEndToEndFlow"
```

### Run with Verbose Output
```bash
dotnet test --verbosity detailed
```

### Run Tests in Parallel
```bash
dotnet test /p:ParallelizeTestCollections=false
```

### Generate Code Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Headless Mode (Optional)

To run tests without visible browser:
1. Open `Framework/WebDriverFactory.cs`
2. Add to ChromeOptions:
   ```csharp
   options.AddArgument("--headless");
   ```
3. Rebuild and run

## Best Practices

1. **Close other Chrome windows** - Prevents browser conflicts
2. **Disable VPN** - Some VPNs may block the application
3. **Run tests during off-peak hours** - Better performance
4. **Check test reports** - Review HTML reports after each run
5. **Keep test data updated** - Update dropdown values if they change in the application

## Test Data Reference

The following test data is used by default:

| Field | Value |
|-------|-------|
| Username | testautomationofficer@yopmail.com |
| Password | Edk(1Q{{g1 |
| DOB | 01/01/2000 |
| Race | White |
| Sex | Male |
| Hair Color | Brown |
| Offense Type | DWI |
| County | Travis |
| Date of Offense | 01/13/2025 |
| Time of Offense | 14:30 |
| Vehicle Type | Motor Vehicle |
| FST Comments | Passed all field sobriety tests successfully |

To change test data, modify the test method in `Tests/LeadrScoreDWIAutomationTest.cs`.

## Next Steps

1. Install .NET 8.0 SDK
2. Run `.\RunTests.ps1` or `RunTests.bat`
3. Watch the Chrome browser execute the automation
4. Check the generated HTML report in the `Reports` folder
5. Review logs for any issues or improvements needed

## Support

For issues with:
- **Selenium**: https://www.selenium.dev/documentation/
- **NUnit**: https://docs.nunit.org/
- **ExtentReports**: https://extentreports.com/
- **C# .NET**: https://docs.microsoft.com/dotnet/

---

**Happy Testing!** 🚀
