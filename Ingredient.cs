namespace FoodAdvisor;

public class Ingredient
{
    public string Name { get; set; } = "";
    public Ingredient(string name) { Name = name.Trim().ToLower(); }
    public override string ToString() => Name;
}