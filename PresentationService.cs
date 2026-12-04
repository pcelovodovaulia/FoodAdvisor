using System;
using System.Collections.Generic;

namespace FoodAdvisor;

public class PresentationService
{
	public void ShowStepByStep(Recipe recipe)
	{
		Console.WriteLine($"=== Пошаговый рецепт: {recipe.Title} ===");
		for (int i = 0; i < recipe.Steps.Count; i++)
		{
			Console.WriteLine($"Шаг {i + 1}: {recipe.Steps[i]}");
		}
	}
}