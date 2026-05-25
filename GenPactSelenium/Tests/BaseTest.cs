using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace GenPactSelenium.Tests
{
    [TestClass]
    public class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected HttpClient httpClient;

        const string baseUrl = "https://en.wikipedia.org/wiki/Playwright_(software)";

        [TestInitialize]
        public void TestInitializer()
        {
            driver = new ChromeDriver();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            httpClient = new HttpClient();

            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(baseUrl);            
        }

        [TestCleanup]
        public void TestCleanup()
        {
            driver.Quit();
            httpClient.Dispose();
        }

    }
}
