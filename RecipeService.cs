public List<Recipe> FindByIngredients(List<Recipe> allRecipes, List<string> userIngredients)
{
    var result = new List<Recipe>();
    foreach (var recipe in allRecipes)
    {
        // проверяем, есть ли хотя бы один ингредиент из введенных
        if (recipe.Ingredients.Any(i => userIngredients.Contains(i.Name)))
            result.Add(recipe);
    }
    return result;
}