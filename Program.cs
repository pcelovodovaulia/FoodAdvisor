using System;
using System.Collections.Generic;
using FoodAdvisor;

namespace FoodAdvisor
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Создаем тестовые данные
            var recipes = new List<Recipe>
            {
                new Recipe {
                    Title = "Тирамису из греческого йогурта с белевской пастилой",
                    Ingredients = { new Ingredient("греческий йогурт"), new Ingredient("пастила"), new Ingredient("какао") },
                    Steps = { "Смешать йогурт с пастилой", "Посыпать какао", "Убрать в холод на час" },
                    Tags = { "сладкое", "десерт" },
                    VideoUrl = "https://tiktok.com/tiramisu"
                },
                new Recipe {
                    Title = "Острый куриный суп",
                    Ingredients = { new Ingredient("курица"), new Ingredient("перец чили"), new Ingredient("лук") },
                    Steps = { "Сварить бульон", "Добавить чили", "Варить 15 мин" },
                    Tags = { "острое", "обед" },
                    VideoUrl = "https://tiktok.com/spicy-soup"
                }
            };

            var recService = new RecipeService();
            var presentService = new PresentationService();

            // 2. Тестируем поиск по ингредиентам (функция Участника 1)
            Console.WriteLine("--- Поиск по ингредиентам (курица, чили) ---");
            var found = recService.FindByIngredients(recipes, new List<string> { "курица", "чили" });

            if (found.Count == 0)
            {
                Console.WriteLine("Ничего не найдено.");
            }
            else
            {
                foreach (var r in found) Console.WriteLine($"Найдено: {r.Title}");
            }

            // 3. Тестируем пошаговый формат (функция Участника 2)
            if (found.Count > 0)
            {
                Console.WriteLine("\n--- Пошаговый рецепт ---");
                presentService.ShowStepByStep(found[0]);

                Console.WriteLine("\n--- Формат TikTok ---");
                presentService.ShowTikTokFormat(found[0]);
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}