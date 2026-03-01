using System;
using System.Threading.Tasks;
using PokemonApp.AppServices;
using Personaje.Modelos;

//Kenneth Edgardo Ramirez Alvarez_20241900233
class Program
{
    static PokemonService servicio = new PokemonService();

    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine("\n********************************");
            Console.WriteLine("       POKEMON SEARCH APP       ");
            Console.WriteLine("********************************");
            Console.WriteLine("1. Buscar Pokemon por nombre");
            Console.WriteLine("2. Salir");
            Console.Write("Opcion: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    await BuscarPokemon();
                    break;
                case "2":
                    continuar = false;
                    Console.WriteLine("Hasta luego!");
                    break;
                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }
        }
    }

    static async Task BuscarPokemon()
    {
        Console.Write("\nIngresa el nombre del Pokemon (ej: pikachu): ");
        string nombre = Console.ReadLine().ToLower().Trim();

        Pokemon pokemon = await servicio.BuscarPokemon(nombre);

        if (pokemon == null) return;

        Console.WriteLine("\n--------------------------------");
        Console.WriteLine($"  Nombre : {pokemon.name.ToUpper()}");
        Console.Write("  Tipo   : ");
        foreach (var t in pokemon.types)
            Console.Write(t.type.name + " ");
        Console.WriteLine("\n--------------------------------");
    }
}