using System;
using System.Collections.Generic;
using System.Text;

namespace QuoteOfTheDay.Storage
{
    public static class QuoteStorage
    {
        private const string QuoteTextKey = "quote_text";
        private const string QuoteAuthorKey = "quote_author";

        public static void SaveQuote (string text, string author)
        {
            Preferences.Set(QuoteTextKey, text);
            Preferences.Set(QuoteAuthorKey, author);
        }

        public static (string Text, string Author) LoadQuote()
        {
            var text = Preferences.Get(QuoteTextKey, string.Empty);
            var author = Preferences.Get(QuoteAuthorKey, string.Empty);
            return (text, author);
        }
    }
}
