using System;

namespace EternalQuest
{
    public abstract class Goal
    {
        private string _name;
        private string _description;
        private int _points;

        protected Goal(string name, string description, int points)
        {
            _name = name;
            _description = description;
            _points = points;
        }

        public string Name
        {
            get => _name;
            protected set => _name = value;
        }

        public string Description
        {
            get => _description;
            protected set => _description = value;
        }

        public int Points
        {
            get => _points;
            protected set => _points = value;
        }

        public abstract int RecordEvent();

        public abstract bool IsComplete();

        public virtual string GetDetailsString()
        {
            string checkbox = IsComplete() ? "[X]" : "[ ]";
            return $"{checkbox} {_name} ({_description})";
        }

        public abstract string GetStringRepresentation();

        protected static string EscapeField(string value)
        {
            return (value ?? string.Empty).Replace("|", "/");
        }
    }
}
