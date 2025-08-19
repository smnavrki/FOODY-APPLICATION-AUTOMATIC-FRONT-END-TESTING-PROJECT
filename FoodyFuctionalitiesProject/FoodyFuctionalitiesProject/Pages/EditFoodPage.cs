

using OpenQA.Selenium;

namespace FoodyFuctionalitiesProject.Pages
{
    public class EditFoodPage : BasePage
    {
        public EditFoodPage(IWebDriver driver) : base(driver) 
        {
            
        }

        public IWebElement eFoodNameField => driver.FindElement(By.XPath("//input[@name='Name']"));
        public IWebElement eFoodDescribeField => driver.FindElement(By.XPath("//input[@name='Description']"));
        public IWebElement eFoodPictureField => driver.FindElement(By.XPath("//input[@name='Url']"));
        public IWebElement FoodEditButton => driver.FindElement(By.XPath("//button[@type='submit']"));

        public void EditFoodMeth(string foodName, string foodDescription, string foodPicture)
        {


            eFoodNameField.Clear();
            eFoodNameField.SendKeys(foodName);
            eFoodDescribeField.Clear();
            eFoodDescribeField.SendKeys(foodDescription);
            eFoodPictureField.Clear();
            eFoodPictureField.SendKeys(foodPicture);

            FoodEditButton.Click();

        }

    }
}
