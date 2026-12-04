public List<Recipe> FindByIngredients(List<Recipe> allRecipes, List<string> userIngredients)
{
    if (allRecipes == null) throw new ArgumentNullException(nameof(allRecipes));
    if (userIngredients == null || userIngredients.Count == 0) return new List<Recipe>();

    var normalizedInput = userIngredients.Select(i => i.Trim().ToLower()).ToHashSet();
    return allRecipes.Where(r => r.Ingredients.Any(i => normalizedInput.Contains(i.Name))).ToList();
}



