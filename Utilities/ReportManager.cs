using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace SeleniumAutomation.Utilities
{
    public class ReportManager
    {
        private ExtentReports extent;
        private ExtentTest test;
        private string reportPath;

        public ReportManager()
        {
            string reportDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            
            if (!Directory.Exists(reportDirectory))
            {
                Directory.CreateDirectory(reportDirectory);
            }

            reportPath = Path.Combine(reportDirectory, $"ExtentReport_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.html");
        }

        public void CreateReport(string reportName)
        {
            var htmlReporter = new ExtentHtmlReporter(reportPath);
            htmlReporter.Config.ReportName = reportName;
            htmlReporter.Config.DocumentTitle = "LeadrScore Automation Test Report";

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        public void CreateTest(string testName)
        {
            test = extent.CreateTest(testName);
        }

        public void LogPass(string message)
        {
            if (test != null)
            {
                test.Pass(message);
            }
        }

        public void LogFail(string message)
        {
            if (test != null)
            {
                test.Fail(message);
            }
        }

        public void LogInfo(string message)
        {
            if (test != null)
            {
                test.Info(message);
            }
        }

        public void FlushReport()
        {
            if (extent != null)
            {
                extent.Flush();
            }
        }

        public string GetReportPath()
        {
            return reportPath;
        }
    }
}
