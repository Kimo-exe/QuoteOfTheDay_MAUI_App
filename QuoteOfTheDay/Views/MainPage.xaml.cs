using QuoteOfTheDay.ViewModels;
using QuoteOfTheDay.Views;


namespace QuoteOfTheDay.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }

}
