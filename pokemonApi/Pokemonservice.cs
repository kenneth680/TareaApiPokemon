using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using PokemonApp.AppServices;
using Personaje.Modelos;

namespace PokemonApp.AppServices
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        public async Task<Pokemon>BuscarPokemon(string nombre)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"pokemon/{nombre}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"No se encontro el Pokemon '{nombre}'.");
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<Pokemon>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }
}