using Core.Entities;

namespace Core.Factories
{
    public interface IAnimalFactory
    {
        Animal CreateAnimal(string name);
    }
}