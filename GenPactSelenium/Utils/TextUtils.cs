using System.Text.RegularExpressions;

namespace GenPactSelenium.Utils
{
    public static class TextUtils
    {
        public static string TextNormalization(string text)
        {
            text = text.ToLower();
            text = Regex.Replace(text, @"[^a-z0-9\s]", "");
           
            return text;
        }

        public static int CountUniqueWords(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var distinctWords = words.Distinct();
                       
            return words.Distinct().Count();
        }

    }
}
