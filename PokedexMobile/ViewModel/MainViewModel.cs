using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PokedexMobile.JsonModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokedexMobile.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private PokemonService _pokemonService;

        public MainViewModel(PokemonService pokemonService)
        {
            Items = new();
            _pokemonService = pokemonService;

            _ = LoadDataAsync();
        }

        [ObservableProperty]
        ObservableCollection<PokemonJsonModel> items;

        [ObservableProperty]
        ObservableCollection<PokemonJsonModel> displayItems;

        [ObservableProperty]
        string search;

        [ObservableProperty]
        bool isLoading = false;

        [ObservableProperty]
        bool isRefreshing = false;

        [RelayCommand]
        async Task LoadDataAsync()
        {
            IsLoading = true;

            foreach (var i in await _pokemonService.GetPokemonPagedAsync(Items.Count, 5))
            {
                Items.Add(i);
            }

            IsLoading = false;
        }

        [RelayCommand]
        async Task Tap(PokemonJsonModel model)
        {
            await Shell.Current.GoToAsync(nameof(DetailPage),
                new Dictionary<string, object>()
                {
                    {"Model", model }
                });
        }

        [RelayCommand]
        async Task RefreshDataAsync()
        {
            IsRefreshing = true;

            for (int i = 0; i < Items.Count; i++)
            {
                Items[i] = await _pokemonService.GetPokemonByIdAsync(Items[i].Id);
            }

            IsRefreshing = false;
        }
    }
}
