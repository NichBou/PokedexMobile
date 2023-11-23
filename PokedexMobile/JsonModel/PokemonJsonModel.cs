using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokedexMobile.JsonModel
{
    public class PokemonJsonModel
    {
        [JsonProperty("abilities")]
        public List<AbilityJsonModel> Abilities { get; set; }

        [JsonProperty("base_experience")]
        public int BaseExperience { get; set; }

        [JsonProperty("height")]
        public int Height { get; set; }

        //[JsonProperty("held_items")]
        //public List<object> HeldItems { get; set; }

        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("is_default")]
        public bool IsDefault { get; set; }

        [JsonProperty("location_area_encounters")]
        public string LocationAreaEncounters { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("order")]
        public int Order { get; set; }

        //[JsonProperty("past_abilities")]
        //public List<object> PastAbilities { get; set; }

        //[JsonProperty("past_types")]
        //public List<object> PastTypes { get; set; }

        //[JsonProperty("species")]
        //public Species Species { get; set; }

        [JsonProperty("sprites")]
        public SpritesJsonModel Sprites { get; set; }


        //[JsonProperty("types")]
        //public List<Type> Types { get; set; }

        [JsonProperty("weight")]
        public int Weight { get; set; }
    }
}
