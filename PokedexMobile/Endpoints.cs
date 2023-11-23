using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokedexMobile
{
    public static class Endpoints
    {
        private const string APIEndpoint = "https://pokeapi.co/api/v2/";
        private const string PokemonEndpoint = APIEndpoint + "pokemon/";

        public static string GetPokemonPagedEndpoint(int offset, int limit)
        {
            return PokemonEndpoint + "?offset=" + offset + "&limit=" + limit;
        }

        public static string GetPokemonIdEndpoint(int id)
        {
            return PokemonEndpoint + id;
        }
    }
}
