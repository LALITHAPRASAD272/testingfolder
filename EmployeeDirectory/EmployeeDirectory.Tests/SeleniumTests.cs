using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EmployeeDirectory.Tests
{
    public class SeleniumTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();

            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--window-size=1920,1080");

            driver = new ChromeDriver(options);
        }

        [Test]
        public void PageLoadTest()
        {
            driver.Navigate().GoToUrl("http://localhost:5000");
            Assert.IsTrue(driver.Title.Length > 0);
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
        }
    }
}
