

using OpenQA.Selenium;

namespace FoodyFuctionalitiesProject.Pages
{
    public class AddFoodPage : BasePage
    {
        public AddFoodPage(IWebDriver driver) : base(driver)
        {
            
        }

        public string Url = BaseURL + "/Food/Add";

        public IWebElement AddFoodLink => driver.FindElement(By.XPath("//a[text()='Add Food']"));

        public IWebElement FoodNameField => driver.FindElement(By.XPath("//input[@name='Name']"));
        public IWebElement FoodDescribeField => driver.FindElement(By.XPath("//input[@name='Description']"));
        public IWebElement FoodPictureField => driver.FindElement(By.XPath("//input[@name='Url']"));
        public IWebElement FoodAddButton => driver.FindElement(By.XPath("//button[@type='submit']"));

        public IWebElement MainErrorMessage => driver.FindElement(By.XPath("//div[@class='text-danger validation-summary-errors']//li"));


        public void OpenAddFoodPgMeth()
        {
            driver.Navigate().GoToUrl(Url);
        }

        public void AddFoodMeth(string foodName, string foodDescription, string foodPicture)
        {
           

            FoodNameField.Clear();
            FoodNameField.SendKeys(foodName);
            FoodDescribeField.Clear();
            FoodDescribeField.SendKeys(foodDescription);
            FoodPictureField.Clear();
            FoodPictureField.SendKeys(foodPicture);

            FoodAddButton.Click();








        }

    }
}
