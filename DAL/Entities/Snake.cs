using Core.Interfaces;

namespace Core.Entities
{
    public class Snake : Animal, ICrawlable
    {
        public Snake(string name) : base(name, "Змія") { }

        public void Crawl()
        {
            if (!IsAlive) 
                return;

            Notify($"{Name} тихо повзе по підлозі.");
        }
    }
}