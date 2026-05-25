using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace GenPactSelenium.POM
{
    public class MediaWikiPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public MediaWikiPage(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver;
            this.wait = wait;
        }

        #region Sections

        public void GoToSection(string sectionName)
        {           
            var sectionLink = wait.Until(d =>
            {
                var element = d.FindElement(By.LinkText(sectionName));

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });

            sectionLink.Click();

            // wait until section is loaded/opened
            wait.Until(d =>
                d.FindElement(By.Id(
                    sectionName.Replace(" ", "_")
                )).Displayed
            );
        }

        public string GetSectionText(string sectionName)
        {
            var sectionTextId = sectionName.Replace(" ", "_");
            var heading = driver.FindElement(By.Id(sectionTextId));

            var parentHeading = heading.FindElement(By.XPath("./ancestor::div[contains(@class,'mw-heading')]"));

            switch (sectionTextId)
            {
                case "Debugging_features":
                    var paragraph = parentHeading.FindElement(By.XPath("following-sibling::p[1]"));
                    var list = parentHeading.FindElement(By.XPath("following-sibling::ul[1]"));
                    var text = $"{paragraph.Text} {list.Text}";
                    return text;

                default:
                    throw new ArgumentException(
                        $"Section '{sectionTextId}' is not supported."
                    );
            }
            
        }

        #endregion

        #region Microsoft Development tools
        public void ExpandMicrosoftDevelopmentToolsSection()
        {
            var section = wait.Until(d => d.FindElement(By.CssSelector("[id^='Microsoft_development_tools']")));

            var table = section.FindElement(By.XPath("./ancestor::table[1]"));

            var showButton = wait.Until(d => table.FindElement(By.CssSelector("button.mw-collapsible-toggle")));

            if (showButton.Displayed && showButton.Enabled)
            {
                showButton.Click();
            }
        }


        public List<string> GetTechnologiesWithoutLinks()
        {
            var table = wait.Until(d => d.FindElement(By.CssSelector("table.navbox-inner")));

            var technologies = table.FindElements(By.CssSelector("td.navbox-list li"));

            List<string> technologiesWithoutLinks = new();

            foreach (var technology in technologies)
            {
                var links = technology.FindElements(By.XPath("./a"));

                var technologyName = GetDirectText(technology);

                if (links.Count == 0 && !string.IsNullOrWhiteSpace(technologyName))
                {
                    technologiesWithoutLinks.Add(technologyName);
                }
            }

            return technologiesWithoutLinks;
        }

        private string GetDirectText(IWebElement element)
        {
            return (string)((IJavaScriptExecutor)driver).ExecuteScript(
                "return Array.from(arguments[0].childNodes)" +
                ".filter(node => node.nodeType === Node.TEXT_NODE)" +
                ".map(node => node.textContent.trim())" +
                ".filter(text => text.length > 0)" +
                ".join(' ');",
                element
            );
        }
        #endregion


        #region ChangeColor

        public void ClickOnDarkButton()
        {
            var darkRadio = driver.FindElement(By.Id("skin-client-pref-skin-theme-value-night"));

            if (!darkRadio.Selected)
            {
                darkRadio.Click(); 
            }
        }

        public bool IsDarkModeEnabled()
        {
            return wait.Until(d =>
            {
                var html = d.FindElement(By.TagName("html"));

                string theme = html.GetAttribute("class");

                return theme.Contains("skin-theme-clientpref-night");
            });
        }

        #endregion
    }
}
