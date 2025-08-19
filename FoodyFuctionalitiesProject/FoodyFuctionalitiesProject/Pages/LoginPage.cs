

using OpenQA.Selenium;

namespace FoodyFuctionalitiesProject.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver) : base(driver)
        {
            
        }

        public string Url = BaseURL + "/User/Login";

        public IWebElement UserNameField => driver.FindElement(By.XPath("//input[@name='Username']"));
        public IWebElement PasswordField => driver.FindElement(By.XPath("//input[@name='Password']"));
        public IWebElement LoginButton => driver.FindElement(By.XPath("//button[@type='submit']"));


        public void OpenLoginPgMeth ()
        {
            driver.Navigate().GoToUrl(Url);
        }

        public void LoginMeth(string user, string password)
        {
            OpenLoginPgMeth();
            UserNameField.Clear();
            UserNameField.SendKeys(user);
            PasswordField.Clear();
            PasswordField.SendKeys(password);
            LoginButton.Click();
            

        }

    }
}
