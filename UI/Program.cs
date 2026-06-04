using Core.Entities;
using Core.Factories;
using Core.Interfaces;
using Core.Logic;
using System;
using UI.Services;

namespace UI
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var owner = new Owner("Гравець");
            Animal? myPet = null;

            var factories = new Dictionary<string, IAnimalFactory>
            {
                { "1", new CatFactory() },
                { "2", new ParrotFactory() },
                { "3", new SnakeFactory() }
            };

            while (myPet == null)
            {
                Console.Clear();
                Console.WriteLine("=== СИМУЛЯТОР ТВАРИН (Design Patterns) ===");
                Console.WriteLine("1. Кіт");
                Console.WriteLine("2. Папуга");
                Console.WriteLine("3. Змія");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";

                if (factories.ContainsKey(choice))
                {
                    Console.Write("Введіть ім'я тварини: ");
                    string name = Console.ReadLine() ?? "Безіменний";
                    if (string.IsNullOrWhiteSpace(name)) name = "Безіменний";

                    myPet = factories[choice].CreateAnimal(name);
                }
                else
                {
                    Console.WriteLine("Невірний вибір. Натисніть Enter.");
                    Console.ReadLine();
                }
            }

            myPet.StatusChanged += (sender, e) =>
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[ПОДІЯ]: {e.Message}");
                Console.ResetColor();
            };

            owner.Adopt(myPet);
 
            Console.Clear();

            while (myPet.IsAlive)
            {
                Console.Clear();
                
                DisplayService.ShowStatus(myPet);

                Console.WriteLine("\nДІЇ ХАЗЯЇНА ТА ЧАС:");
                Console.WriteLine("1. Погодувати");
                Console.WriteLine("2. Прибрати");
                Console.WriteLine("3. Пропустити 2 години");
                Console.WriteLine("4. Пропустити 8 годин (Сон)");

                Console.WriteLine("\nДІЇ ТВАРИНИ:");

                if (myPet is IMovable) 
                    Console.WriteLine("5. Йти / Бігти");
                if (myPet is IFlyable) 
                    Console.WriteLine("6. Летіти");
                if (myPet is ICrawlable) 
                    Console.WriteLine("7. Повзти");
                if (myPet is ISpeakable) 
                    Console.WriteLine("8. Говорити");
                Console.WriteLine("0. Вихід");
                Console.Write("\nВаш вибір: ");

                string input = Console.ReadLine()?.ToUpper() ?? "";
                Console.WriteLine(); 

                switch (input)
                {
                    case "1": myPet.Eat();
                        break;
                    case "2": myPet.Clean();
                        break;
                    case "3": myPet.PassTime(2); 
                        break;
                    case "4": myPet.PassTime(8); 
                        break;
                    case "5":
                        if (myPet is IMovable movable)
                        {
                            movable.Walk();
                            movable.Run();
                        }
                        break;
                    case "6":
                        if (myPet is IFlyable flyable) flyable.Fly();
                        break;
                    case "7":
                        if (myPet is ICrawlable crawlable) crawlable.Crawl();
                        break;
                    case "8":
                        if (myPet is ISpeakable speakable) speakable.Speak();
                        break;
                    case "0": return;
                    default: Console.WriteLine("Невідома команда."); break;
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження");
                Console.ReadLine();
                Console.Clear();
            }

            Console.Clear();
            DisplayService.ShowStatus(myPet);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nГРА ЗАКІНЧЕНА. Тварина загинула через неналежний догляд.");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}