using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using NUnit.Framework;

namespace Testing8Lab
{
    public class Tests
    {
        [TestCase]
        public void InputRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "https://avidreaders.ru/";

            IWebElement search = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[4]/input"));
            search.SendKeys("Крутая книга");

            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[4]/div[1]"));
            button.Click();
        }

        [TestCase]
        public void BooksRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "https://avidreaders.ru/";

            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[5]/ul/li[1]/a"));
            button.Click();
        }

        [TestCase]
        public void LoginRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "https://avidreaders.ru/";

            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[5]/ul/li[5]/div"));
            button.Click();

        }

        [TestCase]
        public void AuthorsRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "https://avidreaders.ru/";

            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[5]/ul/li[2]/a"));
            button.Click();
        }

        [TestCase]
        public void GenresRequest()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver(options);
            webDriver.Url = "https://avidreaders.ru/";

            IWebElement button = webDriver.FindElement(By.XPath("/html/body/div[1]/div/div[5]/ul/li[3]/a"));
            button.Click();
        }

    }
}
