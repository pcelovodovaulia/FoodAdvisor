public List<Recipe> FindByIngredients(List<Recipe> allRecipes, List<string> userIngredients)
{
    var normalizedInput = userIngredients.Select(i => i.Trim().ToLower()).ToHashSet();
    return allRecipes.Where(r => r.Ingredients.Any(i => normalizedInput.Contains(i.Name))).ToList();
}