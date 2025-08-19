

using FoodyFuctionalitiesProject.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace FoodyFuctionalitiesProject.Tests
{
    public class BaseTest
    {
        public IWebDriver driver;

        public LoginPage loginPage;
        public AddFoodPage addFoodPage;
        public AllFoodsPage allFoodPage;
        public EditFoodPage editFoodPage;



        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddUserProfilePreference("profile.password-managment-enabled", false);
            chromeOptions.AddArgument("--disable-search-engine-choice-screen");
            driver = new ChromeDriver(chromeOptions);

            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);

            loginPage = new LoginPage(driver);
            addFoodPage = new AddFoodPage(driver);
            allFoodPage = new AllFoodsPage(driver);
            editFoodPage = new EditFoodPage(driver);



            loginPage.LoginMeth("SIMO1", "123456");




        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver?.Quit();
            driver?.Dispose();

        }
        
        public string GenerateRandom()
        {
            var random = new Random();
            string result = random.Next(1000,9999).ToString();
            return result;
        }
    }
}
