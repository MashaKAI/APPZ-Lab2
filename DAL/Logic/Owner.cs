using Core.Entities;
using Core.Events;
using System;

namespace Core.Logic
{
    public class Owner
    {
        public string Name { get; }
        public Animal? Pet { get; private set; }

        public Owner(string name) => Name = name;

        public void Adopt(Animal animal)
        {
            if (Pet != null) throw new Exception("У хазяїна може бути тільки одна тварина!");
            Pet = animal;

            Pet.StatusChanged += HandlePetStatusChanged;
        }

        private void HandlePetStatusChanged(object? sender, AnimalStatusEventArgs e)
        {
            
        }

        public void FeedPet() => Pet?.Eat();
        public void CleanPetArea() => Pet?.Clean();
        public void WaitTime(int hours) => Pet?.PassTime(hours);
    }
}