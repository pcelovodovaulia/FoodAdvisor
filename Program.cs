<<<<<<< HEAD
namespace FoodAdvisor;

public class Recipe
{
    public string Title { get; set; } = "";
    public List<Ingredient> Ingredients { get; set; } = new();
    public List<string> Steps { get; set; } = new();
    public List<string> Tags { get; set; } = new();   // "сладкое", "острое", "завтрак"...
    public string VideoUrl { get; set; } = "";        // "тикток-формат"
}


using FoodAdvisor;

Console.WriteLine("Программу запустила Юля");
Console.WriteLine("Программу запустил Участник 2");
