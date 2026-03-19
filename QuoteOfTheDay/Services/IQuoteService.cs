using System;
using System.Collections.Generic;
using System.Text;

namespace QuoteOfTheDay.Services
{
    public interface IQuoteService
    {
        Task<Quote> GetRandomQuoteAsync();
    }
}
