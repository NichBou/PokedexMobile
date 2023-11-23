using CommunityToolkit.Mvvm.ComponentModel;
using PokedexMobile.JsonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PokedexMobile.ViewModel
{
    [QueryProperty("Model", "Model")]
    public partial class DetailViewModel : ObservableObject
    {
        [ObservableProperty]
        PokemonJsonModel model;
    }
}
