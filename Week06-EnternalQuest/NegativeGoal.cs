using System;

namespace EternalQuest
{
    // Creative goal type: tracks setbacks/bad habits and deducts points when recorded.
    public class NegativeGoal : Goal
    {
        private int _timesLogged;

        public NegativeGoal(string name, string description, int penaltyPoints, int timesLogged = 0)
            : base(name, description, Math.Abs(penaltyPoints))
        {
            _timesLogged = Math.Max(0, timesLogged);
        }

        public override int RecordEvent()
        {
            _timesLogged++;
            Console.WriteLine($"Setback recorded for '{Name}' (logged {_timesLogged} times). Penalty: -{Points} points.");
            return -Points;
        }

        public override bool IsComplete()
        {
            return false;
        }

        public override string GetDetailsString()
        {
            return $"[!] {Name} ({Description}) -- Penalty: -{Points} pts (Logged {_timesLogged} times)";
        }

        public override string GetStringRepresentation()
        {
            return $"NegativeGoal|{EscapeField(Name)}|{EscapeField(Description)}|{Points}|{_timesLogged}";
        }
    }
}
