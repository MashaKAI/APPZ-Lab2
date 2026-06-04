using Core.Interfaces;

namespace Core.Entities
{
    public class Cat : Animal, IMovable, ISpeakable
    {
        public Cat(string name) : base(name, "Кіт") { }

        public void Walk()
        {
            if (!IsAlive) return;
            Notify($"{Name} граціозно йде по кімнаті.");
        }

        public void Run()
        {
            if (!IsAlive) return;

            if (CanPerformActiveActions)
            {
                Notify($"{Name} стрімко біжить за уявною мишею!");
            }
            else
            {
                Notify($"{Name} занадто голодний, щоб бігати. Треба поїсти.");
            }
        }

        public void Speak()
        {
            if (!IsAlive) return;
            Notify($"{Name} каже: Мяу!");
        }
    }
}