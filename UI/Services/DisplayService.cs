using Core.Entities;
using System;

namespace UI.Services
{
    public static class DisplayService
    {
        public static void ShowStatus(Animal animal)
        {          
            Console.WriteLine("========================================");
            Console.WriteLine($" ТВАРИНА: {animal.Species} {animal.Name}");
            Console.WriteLine($" СТАН: {(animal.IsAlive ? (animal.IsHappy ? "Щаслива" : "Нещасна") : "Мертва")}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($" Голод: {animal.HoursSinceLastMeal} год. | Гігієна: {animal.HoursSinceLastClean} год.");
            Console.WriteLine($" Їжі за сьогодні: {animal.MealsToday}/5");
            Console.WriteLine($" Здатність бігати/літати: {(animal.CanPerformActiveActions ? "Так" : "Ні (голодна)")}");
            Console.WriteLine("========================================");
        }
    }
}