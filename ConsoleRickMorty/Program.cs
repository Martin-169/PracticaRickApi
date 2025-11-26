using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Personaje
{
    public string Nombre { get; set; }
    public string Estado { get; set; }
    public string Especie { get; set; }
    public string Genero { get; set; }

    public override string ToString()
    {
        return $"{Nombre} ({Especie} - {Estado})";
    }
}

class Program
{
    static HttpClient client = new HttpClient();
    static List<Personaje> personajesGuardados = new List<Personaje>();

    static async Task<JsonDocument?> GetCharacterAsync(string name)
    {
        try
        {
            var response = await client.GetAsync(
                $"https://rickandmortyapi.com/api/character/?name={name.ToLower()}");

            if (!response.IsSuccessStatusCode) return null;

            string json = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(json);
        }
        catch
        {
            return null;
        }
    }

    static async Task BuscarPersonaje()
    {
        Console.Write("Introduce el nombre del personaje: ");
        string nombre = Console.ReadLine();

        var data = await GetCharacterAsync(nombre);
        if (data == null || !data.RootElement.TryGetProperty("results", out var results))
        {
            Console.WriteLine("Personaje no encontrado.");
            return;
        }

        var personajeJson = results[0];

        Personaje p = new Personaje()
        {
            Nombre = personajeJson.GetProperty("name").GetString(),
            Estado = personajeJson.GetProperty("status").GetString(),
            Especie = personajeJson.GetProperty("species").GetString(),
            Genero = personajeJson.GetProperty("gender").GetString()
        };

        Console.WriteLine($"\nNombre: {p.Nombre}");
        Console.WriteLine($"Estado: {p.Estado}");
        Console.WriteLine($"Especie: {p.Especie}");
        Console.WriteLine($"Género: {p.Genero}");

        Console.Write("\n¿Quieres guardarlo en tu lista? (s/n): ");
        if (Console.ReadLine()?.ToLower() == "s")
        {
            personajesGuardados.Add(p);
            Console.WriteLine("Personaje guardado.");
        }
    }

    static void ListarPersonajes()
    {
        Console.WriteLine("\n=== MIS PERSONAJES ===");

        if (personajesGuardados.Count == 0)
        {
            Console.WriteLine("No tienes personajes guardados todavía.");
            return;
        }

        for (int i = 0; i < personajesGuardados.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {personajesGuardados[i]}");
        }
    }

    static async Task Main()
    {
        int opcion = 0;

        while (opcion != 3)
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Buscar personaje por nombre");
            Console.WriteLine("2. Listar personajes guardados");
            Console.WriteLine("3. Salir");

            Console.Write("Elige una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1: await BuscarPersonaje();
                break;

                case 2: ListarPersonajes(); 
                break;

                case 3: Console.WriteLine("Saliendo..."); 
                break;
                
                default: Console.WriteLine("Opción inválida."); 
                break;
            }
        }
    }
}