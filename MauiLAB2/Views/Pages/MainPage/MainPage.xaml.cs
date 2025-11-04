using MauiLAB2.ViewModels.Pages;

namespace MauiLAB2.Views.Pages.MainPage
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel();
        }
    }
}