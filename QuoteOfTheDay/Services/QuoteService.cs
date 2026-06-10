using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace QuoteOfTheDay.Services
{
    public class QuoteService : IQuoteService
    {
        private readonly HttpClient _httpClient = new();

        public async Task<Quote> GetRandomQuoteAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<QuotableResponse>(
                "https://api.quotable.io/random");

                if (response == null)
                    return new Quote { Text = "error while loading quote", Author = "Press refresh" };

                return new Quote
                {
                    Text = response.Content,
                    Author = response.Author
                };
            }
            catch
            {
                return new Quote
                {
                    Text = "Er is iets fout gegaan met het laden van quotes, druk op refresh",
                    Author = "Akram Sobh"
                };
                
            }
        }
    }

    public class QuotableResponse
    {
        public string Content { get; set; }
        public string Author { get; set; }
    }
}
