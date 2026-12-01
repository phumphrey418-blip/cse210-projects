using System;

namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _amountCompleted;
        private int _target;
        private int _bonus;

        public ChecklistGoal(
            string name,
            string description,
            int points,
            int target,
            int bonus,
            int amountCompleted = 0)
            : base(name, description, points)
        {
            _target = Math.Max(1, target);
            _bonus = Math.Max(0, bonus);
            _amountCompleted = Math.Max(0, amountCompleted);
        }

        public override int RecordEvent()
        {
            if (IsComplete())
            {
                Console.WriteLine($"'{Name}' has already reached its target of {_target} completions.");
                return 0;
            }

            _amountCompleted++;
            int totalEarned = Points;

            if (IsComplete())
            {
                totalEarned += _bonus;
                Console.WriteLine($"Goal complete! You earned {Points} points plus a {_bonus}-point bonus ({totalEarned} points total)!");
            }
            else
            {
                Console.WriteLine($"Progress recorded! You earned {Points} points ({_amountCompleted}/{_target}).");
            }

            return totalEarned;
        }

        public override bool IsComplete()
        {
            return _amountCompleted >= _target;
        }

        public override string GetDetailsString()
        {
            string checkbox = IsComplete() ? "[X]" : "[ ]";
            return $"{checkbox} {Name} ({Description}) -- Completed {_amountCompleted}/{_target} times";
        }

        public override string GetStringRepresentation()
        {
            return $"ChecklistGoal|{EscapeField(Name)}|{EscapeField(Description)}|{Points}|{_bonus}|{_target}|{_amountCompleted}";
        }
    }
}
