using PokedexMobile.JsonModel;
using PokedexMobile.ViewModel;

namespace PokedexMobile;

public partial class DetailPage : ContentPage
{
	public DetailPage(DetailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}