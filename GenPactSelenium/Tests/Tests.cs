using GenPactSelenium.API;
using GenPactSelenium.POM;
using GenPactSelenium.Utils;

namespace GenPactSelenium.Tests
{
    [TestClass]
    public class Tests : BaseTest
    {    
        
        [TestMethod]
        [TestCategory("UI")]
        [TestCategory("API")]
        [DataRow("Debugging features", DisplayName = "Unique Words for 'Debugging features' section")]
        public async Task CountUniqueWordsOfSectionByUiAndApi(string sectionName)
        {
            var mediaWikiPage = new MediaWikiPage(driver, wait);
            var mediaWikiAPI = new MediaWikiAPI(httpClient);

            mediaWikiPage.GoToSection(sectionName);
            var text = mediaWikiPage.GetSectionText(sectionName);
            var normalizedText = TextUtils.TextNormalization(text);
            var numberOfUniqueWords = TextUtils.CountUniqueWords(normalizedText);
                         
            var apiText = await mediaWikiAPI.GetSectionTextAsync(sectionName);
            var normalizedTextApi = TextUtils.TextNormalization(apiText);
            var numberOfUniqueWordsApi = TextUtils.CountUniqueWords(normalizedTextApi);
            
            Assert.AreEqual(numberOfUniqueWords, numberOfUniqueWordsApi,
                        $"Unique word count mismatch for section '{sectionName}'. " +
                        $"UI count: {numberOfUniqueWords}, " +
                        $"API count: {numberOfUniqueWordsApi}");
        }



        [TestMethod]
        [TestCategory("UI")]
        public void MicrosoftDevelopmentTools_TechnologyNames_ShouldBeLinks()
        {
            var mediaWikiPage = new MediaWikiPage(driver, wait);

            var sectionName = "External links";
            mediaWikiPage.GoToSection(sectionName);
            mediaWikiPage.ExpandMicrosoftDevelopmentToolsSection();
            var technologiesWithoutLinks = mediaWikiPage.GetTechnologiesWithoutLinks();

            Assert.IsEmpty(technologiesWithoutLinks, "These technologies are not links: " +
                                string.Join(", ", technologiesWithoutLinks));

        }



        [TestMethod]
        [TestCategory("UI")]
        public void ColorBeta_WhenDarkSelected_ShouldEnableDarkMode()
        {
            var mediaWikiPage = new MediaWikiPage(driver, wait);

            mediaWikiPage.ClickOnDarkButton();
            var isDark = mediaWikiPage.IsDarkModeEnabled();
            Assert.IsTrue(isDark, "Dark mode was not enabled.");
        }
       
    }
}
