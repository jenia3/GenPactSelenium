using HtmlAgilityPack;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GenPactSelenium.API
{
    public class MediaWikiAPI
    {
        private readonly HttpClient httpClient;

        public MediaWikiAPI(HttpClient httpClient)
        {
            this.httpClient = httpClient;

            if (!httpClient.DefaultRequestHeaders.UserAgent.Any())
            {
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "WikiDebuggingFeaturesTest/1.0 (yvolkovi@yahoo.com)"
                );
            }
        }
       

        public async Task<string> GetSectionTextAsync(string sectionName)
        {
            string sectionIndex = await GetSectionIndexAsync(sectionName);

            string url =
                "https://en.wikipedia.org/w/api.php" +
                "?action=parse" +
                "&page=Playwright_(software)" +
                $"&section={sectionIndex}" +
                "&prop=text" +
                "&format=json";

            string json = await httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(json);

            string html = document.RootElement
                .GetProperty("parse")
                .GetProperty("text")
                .GetProperty("*")
                .GetString()!;

            HtmlDocument htmlDocument = new();
            htmlDocument.LoadHtml(html);

            var paragraph = htmlDocument.DocumentNode.SelectSingleNode("//p");
            var list = htmlDocument.DocumentNode.SelectSingleNode("//ul");

            if (paragraph == null || list == null)
            {
                throw new Exception($"Content was not found for section '{sectionName}'.");
            }
            string text = $"{paragraph.InnerText} {list.InnerText}";

            text = Regex.Replace(text, @"\[\d+\]", "");
           
            return HtmlEntity.DeEntitize(text).Trim();
        }

        private async Task<string> GetSectionIndexAsync(string sectionName)
        {
            string url =
                "https://en.wikipedia.org/w/api.php" +
                "?action=parse" +
                "&page=Playwright_(software)" +
                "&prop=sections" +
                "&format=json";

            string json = await httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(json);

            var sections = document.RootElement
                .GetProperty("parse")
                .GetProperty("sections")
                .EnumerateArray();

            foreach (var section in sections)
            {
                if (section.GetProperty("line").GetString() == sectionName)
                {
                    return section.GetProperty("index").GetString()!;
                }
            }

            throw new Exception(sectionName + " section was not found.");
        }
    }
}
