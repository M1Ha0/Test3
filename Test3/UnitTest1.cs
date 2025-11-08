using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Test3

{
    [TestFixture]
    public class Tests
    {
        [TestCase]
        public void mainTitle()
        {
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://kbkdist.ru/";
            Assert.That(webDriver.Title, Is.EqualTo("Образовательная платформа Калининградского бизнес-колледжа"));
            webDriver.Close();
            webDriver.Quit();
        }
        [TestCase]
        public void mainGTitle()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArguments("--disable-infobars");
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://mail.ru/";
            IWebElement search = webDriver.FindElement(By.Name("text"));
            search.SendKeys("Планшет");
            IWebElement button = webDriver.FindElement(By.Name("/html/body/main/div[2]/div[3]/div/div[1]/div/form/div[3]/button"));
            button.Click();
            webDriver.Close();
        }
        [TearDown]
        public void testEnd() { 
        
        }
       
    }   
}
