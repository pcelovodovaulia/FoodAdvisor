using System;
using System.Collections.Generic;

namespace FoodAdvisor;

public class PresentationService
{
	public void ShowStepByStep(Recipe recipe)
	{
		if (recipe == null)
		{
			Console.WriteLine("Ошибка: рецепт не найден.");
			return;
		}

		if (recipe.Steps == null || recipe.Steps.Count == 0)
		{
			Console.WriteLine("В этом рецепте пока нет пошаговых инструкций.");
			return;
		}

		Console.WriteLine($"=== Пошаговый рецепт: {recipe.Title} ===");
		for (int i = 0; i < recipe.Steps.Count; i++)
		{
			Console.WriteLine($"\n[Картинка: Шаг {i + 1}]");
			Console.WriteLine($"Действие: {recipe.Steps[i]}");
			Console.WriteLine($"// Комментарий шефа: не торопись на этом этапе!");
		}
	}
}