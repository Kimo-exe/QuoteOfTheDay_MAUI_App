using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using QuoteOfTheDay.Services;

namespace QuoteOfTheDay.ViewModels
{
    public partial class MainPageViewModel : BaseViewModel
    {
        private readonly IQuoteService _quoteService;

        [ObservableProperty]
        private string quote;

        [ObservableProperty]
        private string author;

        [ObservableProperty]
        private bool isBusy;

        public MainPageViewModel(IQuoteService quoteService)
        {
            _quoteService = quoteService;

            var saved = QuoteStorage.LoadQuote();
            Quote = saved.Text;
            Author = saved.Author;
        }

        [RelayCommand]
        public async Task LoadQuoteAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var quote = await _quoteService.GetRandomQuoteAsync();
                Quote = quote.Text;
                Author = quote.Author;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
