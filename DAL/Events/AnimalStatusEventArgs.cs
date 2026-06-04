using System;

namespace Core.Events
{ 
    public class AnimalStatusEventArgs : EventArgs
    {
        public string Message { get; }
        public bool IsAlive { get; }
        public bool IsHappy { get; }

        public AnimalStatusEventArgs(string message, bool isAlive, bool isHappy)
        {
            Message = message;
            IsAlive = isAlive;
            IsHappy = isHappy;
        }
    }
}