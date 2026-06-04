using System;
using Core.Events;

namespace Core.Entities
{
    public abstract class Animal
    {
        public string Name { get; }
        public string Species { get; }

        public int HoursSinceLastMeal { get; private set; }
        public int HoursSinceLastClean { get; private set; }
        public int HoursLivedToday { get; private set; }
        public int MealsToday { get; private set; }
 

        public bool IsAlive { get; private set; } = true;
        public bool IsHappy => HoursSinceLastMeal < 12 && HoursSinceLastClean < 12;
        public bool CanPerformActiveActions => HoursSinceLastMeal <= 8;

        public event EventHandler<AnimalStatusEventArgs>? StatusChanged;

        protected Animal(string name, string species)
        {
            Name = name;
            Species = species;
            MealsToday = 1;
        }

        private int _hungerTimer = 0; 
        public void Eat()
        {
            if (!IsAlive) return;

            if (MealsToday >= 5)
            {
                Notify($"{Name} вже абсолютно ситий(а) і відмовляється від їжі! (5/5)");
                return;
            }

            HoursSinceLastMeal = 0;

            _hungerTimer = 0;

            MealsToday++;
            Notify($"{Name} поїв(ла). Поточна ситість: {MealsToday}/5");
        }

        public void PassTime(int hours)
        {
            if (!IsAlive) return;

            HoursSinceLastMeal += hours;
            HoursSinceLastClean += hours;
            HoursLivedToday += hours;

            _hungerTimer += hours;

            while (_hungerTimer >= 8)
            {
                if (MealsToday > 0)
                {
                    MealsToday--;
                    Notify($"[МЕТАБОЛІЗМ] Минуло 8 годин, {Name} знову хоче їсти. Ситість: {MealsToday}/5");
                }
                _hungerTimer -= 8; 
            }

            if (HoursSinceLastMeal >= 24)
            {
                IsAlive = false;
                Notify($"{Name} помер(ла) від крайнього виснаження (24 год без їжі).");
            }
        }

        public void Clean()
        {
            if (!IsAlive) return;
            HoursSinceLastClean = 0;
            Notify($"У {Name} прибрано.");
        }

        protected void Notify(string message)
        {
            var args = new AnimalStatusEventArgs(message, IsAlive, IsHappy);
            StatusChanged?.Invoke(this, args);
        }
    }
}