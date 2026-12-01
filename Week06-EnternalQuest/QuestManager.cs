using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class QuestManager
    {
        private readonly List<Goal> _goals = new List<Goal>();
        private int _score;
        private int _streak;

        public int Score => _score;

        public int Level => (_score / 1000) + 1;

        public string GetRankTitle()
        {
            return Level switch
            {
                1 => "Novice Seeker",
                2 => "Scripture & Habit Ranger",
                3 => "Quest Adept",
                4 => "Vanguard Knight",
                5 => "Eternal Champion",
                _ => "Mythic Eternal Warden"
            };
        }

        public void DisplayPlayerStatus()
        {
            int pointsIntoLevel = _score % 1000;
            int pointsToNextLevel = 1000 - pointsIntoLevel;
            Console.WriteLine();
            Console.WriteLine($"Score: {_score} pts | Level: {Level} ({GetRankTitle()}) | Streak: {_streak} | Next Level in: {pointsToNextLevel} pts");
        }

        public void CreateGoal()
        {
            Console.WriteLine("\nThe types of Goals are:");
            Console.WriteLine("  1. Simple Goal");
            Console.WriteLine("  2. Eternal Goal");
            Console.WriteLine("  3. Checklist Goal");
            Console.WriteLine("  4. Negative Goal (Habit Setback)");
            Console.Write("Which type of goal would you like to create? ");
            string choice = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("What is the name of your goal? ");
            string name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Untitled Goal";
            }

            Console.Write("What is a short description of it? ");
            string description = Console.ReadLine()?.Trim() ?? string.Empty;

            if (choice == "4")
            {
                int penalty = ReadInt("How many points should be deducted when this setback occurs? ");
                _goals.Add(new NegativeGoal(name, description, penalty));
                Console.WriteLine("Negative goal created successfully.");
                return;
            }

            int points = ReadInt("How many points is this goal worth? ");

            switch (choice)
            {
                case "1":
                    _goals.Add(new SimpleGoal(name, description, points));
                    Console.WriteLine("Simple goal created successfully.");
                    break;
                case "2":
                    _goals.Add(new EternalGoal(name, description, points));
                    Console.WriteLine("Eternal goal created successfully.");
                    break;
                case "3":
                    int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
                    int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
                    _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                    Console.WriteLine("Checklist goal created successfully.");
                    break;
                default:
                    Console.WriteLine("Invalid goal type. Returning to menu.");
                    break;
            }
        }

        public void ListGoals()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nYou have no goals saved yet.");
                return;
            }

            Console.WriteLine("\nThe goals are:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nNo goals available to record.");
                return;
            }

            ListGoals();
            int selection = ReadInt("Which goal did you accomplish? ") - 1;

            if (selection < 0 || selection >= _goals.Count)
            {
                Console.WriteLine("Invalid goal number.");
                return;
            }

            int previousLevel = Level;
            Goal goal = _goals[selection];
            int pointDelta = goal.RecordEvent();

            if (pointDelta > 0)
            {
                _streak++;
                int streakBonus = (_streak >= 3) ? 10 : 0;
                if (streakBonus > 0)
                {
                    Console.WriteLine($"Streak bonus ({_streak} consecutive goal logs): +{streakBonus} points!");
                }
                _score += pointDelta + streakBonus;
            }
            else if (pointDelta < 0)
            {
                _streak = 0;
                _score = Math.Max(0, _score + pointDelta);
            }

            if (Level > previousLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You are now Level {Level}: {GetRankTitle()}! ***");
            }

            Console.WriteLine($"You now have {_score} points.");
        }

        public void SaveGoals(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Filename cannot be empty.");
                return;
            }

            try
            {
                using StreamWriter outputFile = new StreamWriter(fileName);
                outputFile.WriteLine($"{_score}|{_streak}");

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }

                Console.WriteLine($"Goals and score saved to '{fileName}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not save file: {ex.Message}");
            }
        }

        public void LoadGoals(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || !File.Exists(fileName))
            {
                Console.WriteLine($"File '{fileName}' was not found.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(fileName);
                if (lines.Length == 0)
                {
                    Console.WriteLine("The selected file is empty.");
                    return;
                }

                List<Goal> loadedGoals = new List<Goal>();
                string[] header = lines[0].Split('|');

                if (!int.TryParse(header[0], out int loadedScore))
                {
                    loadedScore = 0;
                }

                int loadedStreak = 0;
                if (header.Length > 1 && int.TryParse(header[1], out int parsedStreak))
                {
                    loadedStreak = Math.Max(0, parsedStreak);
                }

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split('|');
                    string goalType = parts[0];

                    switch (goalType)
                    {
                        case "SimpleGoal" when parts.Length >= 5:
                            loadedGoals.Add(new SimpleGoal(
                                parts[1],
                                parts[2],
                                int.Parse(parts[3]),
                                bool.Parse(parts[4])));
                            break;

                        case "EternalGoal" when parts.Length >= 5:
                            loadedGoals.Add(new EternalGoal(
                                parts[1],
                                parts[2],
                                int.Parse(parts[3]),
                                int.Parse(parts[4])));
                            break;

                        case "ChecklistGoal" when parts.Length >= 7:
                            loadedGoals.Add(new ChecklistGoal(
                                parts[1],
                                parts[2],
                                int.Parse(parts[3]),
                                int.Parse(parts[5]),
                                int.Parse(parts[4]),
                                int.Parse(parts[6])));
                            break;

                        case "NegativeGoal" when parts.Length >= 5:
                            loadedGoals.Add(new NegativeGoal(
                                parts[1],
                                parts[2],
                                int.Parse(parts[3]),
                                int.Parse(parts[4])));
                            break;
                    }
                }

                _goals.Clear();
                _goals.AddRange(loadedGoals);
                _score = Math.Max(0, loadedScore);
                _streak = loadedStreak;

                Console.WriteLine($"Loaded {_goals.Count} goal(s) from '{fileName}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not load file: {ex.Message}");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid integer.");
            }
        }
    }
}
