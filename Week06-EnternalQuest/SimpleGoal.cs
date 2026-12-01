using System;

namespace EternalQuest
{
    public class SimpleGoal : Goal
    {
        private bool _isComplete;

        public SimpleGoal(string name, string description, int points, bool isComplete = false)
            : base(name, description, points)
        {
            _isComplete = isComplete;
        }

        public override int RecordEvent()
        {
            if (_isComplete)
            {
                Console.WriteLine($"'{Name}' is already completed.");
                return 0;
            }

            _isComplete = true;
            Console.WriteLine($"Congratulations! You completed '{Name}' and earned {Points} points!");
            return Points;
        }

        public override bool IsComplete()
        {
            return _isComplete;
        }

        public override string GetStringRepresentation()
        {
            return $"SimpleGoal|{EscapeField(Name)}|{EscapeField(Description)}|{Points}|{_isComplete}";
        }
    }
}
