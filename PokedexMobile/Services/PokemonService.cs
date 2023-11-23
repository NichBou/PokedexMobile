using Newtonsoft.Json;
using PokedexMobile.JsonModel;
using System.Diagnostics;

namespace PokedexMobile
{
    public class PokemonService
    {
        HttpClient _httpClient;

        public PokemonService()
        {
            this._httpClient = new HttpClient();
        }

        public async Task<PokemonJsonModel> GetPokemonByIdAsync(int id)
        {
            return await GetPokemonByUrlAsync(Endpoints.GetPokemonIdEndpoint(id));
        }

        public async Task<PokemonJsonModel> GetPokemonByUrlAsync(string url)
        {
            PokemonJsonModel model = null;

            try
            {
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    model = JsonConvert.DeserializeObject<PokemonJsonModel>(content);
                    model.Name = CapitalizeName(model.Name);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return model;
        }

        public async Task<List<PokemonJsonModel>> GetPokemonPagedAsync(int offset, int limit)
        {
            List<PokemonJsonModel> result = new();

            try
            {
                // Get PagedResults
                var respone = await _httpClient.GetAsync(Endpoints.GetPokemonPagedEndpoint(offset, limit));
                PokemonPagedListJsonModel pagedResult = JsonConvert.DeserializeObject<PokemonPagedListJsonModel>(await respone.Content.ReadAsStringAsync());

                if (respone.IsSuccessStatusCode)
                {
                    // Convert paged results into list of pokemon
                    foreach (var item in pagedResult.Results)
                    {
                        result.Add(await GetPokemonByUrlAsync(item.Url));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return result;
        }

        private string CapitalizeName(string name)
        {
            return char.ToUpper(name[0]) + name.Substring(1);
        }
    }
}
