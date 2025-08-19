

using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace FoodyFuctionalitiesProject.Pages
{
    public class AllFoodsPage : BasePage
    {
        public AllFoodsPage(IWebDriver driver) : base(driver)
        {
            
        }

        public string Url = BaseURL + "/";

        public IReadOnlyCollection<IWebElement> FoodsListing => driver.FindElements(By.XPath("//section[@id='scroll']"));
        public IWebElement LastShownFoodTitle => FoodsListing.Last().FindElement(By.XPath(".//h2[@class='display-4']"));
        public IWebElement LastShownFoodDescription => FoodsListing.Last().FindElement(By.XPath(".//p[@class='flex-lg-wrap']"));
        public IWebElement LastEditFoodButton => FoodsListing.Last().FindElement(By.XPath(".//a[text()='Edit']"));
        public IWebElement LastDeleteFoodButton => FoodsListing.Last().FindElement(By.XPath(".//a[text()='Delete']"));

        public IWebElement SearchField => driver.FindElement(By.XPath("//input[@class='form-control rounded mt-5 xl']"));
        public IWebElement SearchButton => driver.FindElement(By.XPath("//button[@class='btn btn-primary rounded-pill mt-5 col-2']"));

        public IWebElement NoFoodsMessage => driver.FindElement(By.XPath("//h2[text()='There are no foods :(']"));

       


        public void ClickLastEditMeth()
        {
            Actions actions = new Actions(driver);
            actions.Click(LastEditFoodButton).Perform();
        }

        public void ClickLastDeleteMeth()
        {
            Actions actions = new Actions(driver);
            actions.Click(LastDeleteFoodButton).Perform();
        }

    }
}
