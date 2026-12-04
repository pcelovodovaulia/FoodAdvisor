using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodAdvisor
{
    public class RecipeService
    {
        /// <summary>
        /// Ищет рецепты, которые можно приготовить из имеющихся ингредиентов.
        /// </summary>
        public List<Recipe> FindByIngredients(List<Recipe> allRecipes, List<string> userIngredients)
        {
            if (allRecipes == null) throw new ArgumentNullException(nameof(allRecipes));
            if (userIngredients == null || userIngredients.Count == 0) return new List<Recipe>();

            // нормализуем ввод пользователя для точного сравнения
            var normalizedInput = userIngredients.Select(i => i.Trim().ToLower()).ToHashSet();

            // ищем совпадения
            return allRecipes.Where(r => r.Ingredients.Any(i => normalizedInput.Contains(i.Name))).ToList();
        }
    }
}