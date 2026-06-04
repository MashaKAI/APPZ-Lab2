using Core.Entities;

namespace Core.Factories
{
    public class CatFactory : IAnimalFactory
    {
        public Animal CreateAnimal(string name) => new Cat(name);
    }

    public class ParrotFactory : IAnimalFactory
    {
        public Animal CreateAnimal(string name) => new Parrot(name);
    }

    public class SnakeFactory : IAnimalFactory
    {
        public Animal CreateAnimal(string name) => new Snake(name);
    }
}