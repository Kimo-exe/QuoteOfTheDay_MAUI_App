using System;
using System.Collections.Generic;
using System.Text;

namespace QuoteOfTheDay.Models
{
    public class Quote
    {
        public int QuoteId { get; set; }
        public string Text { get; set; }
        public string Author { get; set; }
    }
}
