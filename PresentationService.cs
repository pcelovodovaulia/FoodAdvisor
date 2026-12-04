using System;
using System.Collections.Generic;

namespace FoodAdvisor;

public class PresentationService
{
	/// <summary>
	/// Выводит рецепт в формате пошаговых инструкций с "картинками" и комментариями.
	/// </summary>
	/// <param name="recipe">Объект рецепта для отображения</param>
	public void ShowStepByStep(Recipe recipe)
	{
		if (recipe == null)
		{
			Console.WriteLine("Ошибка: рецепт не найден.");
			return;
		}

		// Проверка на наличие шагов
		if (recipe.Steps == null || recipe.Steps.Count == 0)
		{
			Console.WriteLine("В этом рецепте пока нет пошаговых инструкций.");
			return;
		}

		Console.WriteLine($"=== Пошаговый рецепт: {recipe.Title} ===");

		// Перебираем все шаги и выводим их с имитацией картинок
		for (int i = 0; i < recipe.Steps.Count; i++)
		{
			Console.WriteLine($"\n[Картинка: Шаг {i + 1}]");
			Console.WriteLine($"Действие: {recipe.Steps[i]}");
			Console.WriteLine($"// Комментарий шефа: не торопись на этом этапе!"); // Доп. текст
		}
	}

    /// <summary>
    /// Показывает рецепт в формате короткого видео (TikTok).
    /// </summary>
    public void ShowTikTokFormat(Recipe recipe)
    {
        if (recipe == null) return; // если рецепта нет - выходим

        // проверяем, есть ли вообще видео
        if (string.IsNullOrEmpty(recipe.VideoUrl))
        {
            Console.WriteLine("Видео для этого рецепта недоступно.");
            return;
        }

        Console.WriteLine($"=== Видео-рецепт (TikTok): {recipe.Title} ===");
        Console.WriteLine($"Ссылка: {recipe.VideoUrl}");
        Console.WriteLine("Воспроизведение...");

        // выводим шаги как кадры
        foreach (var step in recipe.Steps)
        {
            Console.WriteLine($"* Кадр: {step}");
            System.Threading.Thread.Sleep(300);
        }
        Console.WriteLine("[Конец ролика]");
    }
}