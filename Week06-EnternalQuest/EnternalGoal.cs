using System;

namespace EternalQuest
{
    public class EternalGoal : Goal
    {
        private int _timesRecorded;

        public EternalGoal(string name, string description, int points, int timesRecorded = 0)
            : base(name, description, points)
        {
            _timesRecorded = Math.Max(0, timesRecorded);
        }

        public override int RecordEvent()
        {
            _timesRecorded++;
            Console.WriteLine($"Great work! You recorded '{Name}' ({_timesRecorded} total times) and earned {Points} points!");
            return Points;
        }

        public override bool IsComplete()
        {
            return false;
        }

        public override string GetDetailsString()
        {
            return $"[ ] {Name} ({Description}) -- Recorded {_timesRecorded} times";
        }

        public override string GetStringRepresentation()
        {
            return $"EternalGoal|{EscapeField(Name)}|{EscapeField(Description)}|{Points}|{_timesRecorded}";
        }
    }
}
