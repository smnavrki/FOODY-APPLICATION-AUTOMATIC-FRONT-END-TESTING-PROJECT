

namespace FoodyFuctionalitiesProject.Tests
{
    public class FoodyTests : BaseTest
    {
        string LastFoodTitle = "";
        string LastFoodDescription = "";


        [Test,Order(1)]
        public void AddFoodwithInvalidDataTest ()
        {
            addFoodPage.OpenAddFoodPgMeth();
            addFoodPage.AddFoodMeth("", "", "");

            Assert.That(addFoodPage.MainErrorMessage.Text.Trim(), Is.EqualTo("Unable to add this food revue!"), "Main Error Message is not correct");

        }

        [Test,Order(2)]
        public void AddRandomFoodTest()
        {
            addFoodPage.OpenAddFoodPgMeth();

            LastFoodTitle = "RANDOM TITLE " + GenerateRandom();
            LastFoodDescription = "RANDOM DESCRIPTION " + GenerateRandom();


            addFoodPage.AddFoodMeth(LastFoodTitle, LastFoodDescription, "");

            Assert.That(driver.Url, Is.EqualTo("http://softuni-qa-loadbalancer-2137572849.eu-north-1.elb.amazonaws.com:85/"), "Url is not correct");
            Assert.That(allFoodPage.LastShownFoodTitle.Text.Trim(), Is.EqualTo(LastFoodTitle), "Food Title is not correct");

        }

        [Test,Order(3)]
        public void EditLastAddedFoodTest()
        {
            allFoodPage.ClickLastEditMeth();

            editFoodPage.eFoodNameField.Clear();
            editFoodPage.eFoodNameField.SendKeys("EDITED!!!");

            editFoodPage.FoodEditButton.Click();
            Assert.That(allFoodPage.LastShownFoodTitle.Text.Trim(), Is.Not.EqualTo("EDITED!!!"), "Food Title is correct");

        }

        [Test,Order(4)]
        public void SearchForFoodTitleTest()
        {
            allFoodPage.SearchField.Clear();
            allFoodPage.SearchField.SendKeys(LastFoodTitle);
            allFoodPage.SearchButton.Click();
            int numbersOfFoodsFind = allFoodPage.FoodsListing.Count;


            Assert.That(numbersOfFoodsFind, Is.EqualTo(1), "Foods are more than one");
            Assert.That(allFoodPage.LastShownFoodTitle.Text.Trim(), Is.EqualTo(LastFoodTitle), "Food Title is not correct");

        }

        [Test,Order(5)]
        public void DeleteLastAddedFoodTest()
        {

            driver.Navigate().GoToUrl(allFoodPage.Url);

            int before = allFoodPage.FoodsListing.Count;

            allFoodPage.ClickLastDeleteMeth();

            int after = allFoodPage.FoodsListing.Count;

           

            
            Assert.That(before - 1, Is.EqualTo(after), "Food is not deleted");

            Assert.That(allFoodPage.LastShownFoodTitle.Text.Trim(), Is.Not.EqualTo(LastFoodTitle), "Food Title is correct");

        }

        [Test, Order(6)]
        public void SearchForDeletedFoodTest()
        {
            allFoodPage.SearchField.Clear();
            allFoodPage.SearchField.SendKeys(LastFoodTitle);
            allFoodPage.SearchButton.Click();
           


            Assert.That(allFoodPage.NoFoodsMessage.Text.Trim(), Is.EqualTo("There are no foods :("), "No Foods message is not correct");
            Assert.That(allFoodPage.LastShownFoodTitle.Text.Trim(), Is.Not.EqualTo(LastFoodTitle), "Food exists");

        }




    }
}
