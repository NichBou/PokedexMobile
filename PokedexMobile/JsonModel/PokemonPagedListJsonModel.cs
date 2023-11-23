using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokedexMobile.JsonModel
{
    public class PokemonPagedListJsonModel
    {
        [JsonProperty("results")]
        public List<PokemonPagedResultJsonModel> Results { get; set; }
    }
}
