using Core.Interfaces;

namespace Core.Entities
{
    public class Parrot : Animal, IFlyable, ISpeakable
    {
        public Parrot(string name) : base(name, "Папуга") { }

        public void Fly()
        {
            if (!IsAlive) return;

            if (CanPerformActiveActions)
            {
                Notify($"{Name} весело літає під стелею.");
            }
            else
            {
                Notify($"{Name} занадто виснажений для польоту. Потрібна їжа.");
            }
        }

        public void Speak()
        {
            if (!IsAlive) return;
            Notify($"{Name} повторює: 'Хочу крекер!'");
        }
    }
}