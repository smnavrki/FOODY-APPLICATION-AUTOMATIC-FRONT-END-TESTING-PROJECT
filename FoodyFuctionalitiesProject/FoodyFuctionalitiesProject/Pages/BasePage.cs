

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FoodyFuctionalitiesProject.Pages
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        protected static readonly string BaseURL = "http://softuni-qa-loadbalancer-2137572849.eu-north-1.elb.amazonaws.com:85";

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver,TimeSpan.FromSeconds(30));
            
        }

    }
}
