using PokedexMobile.JsonModel;
using PokedexMobile.ViewModel;
using System.ComponentModel;

namespace PokedexMobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}