using System;

// ============================================================================
// EXCEEDING REQUIREMENTS / CREATIVITY SUMMARY:
// 1. Leveling & Quest Ranks: Users level up every 1,000 points and advance
//    through ranks (from Novice Seeker up to Mythic Eternal Warden), with a
//    level-up notification and progress indicator toward the next level.
// 2. Streak Bonus System: Recording positive goal progress builds an active
//    streak and awards +10 bonus points once a 3-event streak is reached.
// 3. NegativeGoal Class: Adds a fourth goal type that deducts points when a
//    negative habit/setback is logged, clamping the score at 0 and resetting
//    the active streak.
// ============================================================================

namespace EternalQuest
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            QuestManager manager = new QuestManager();

            while (true)
            {
                manager.DisplayPlayerStatus();
                Console.WriteLine("\nMenu Options:");
                Console.WriteLine("  1. Create New Goal");
                Console.WriteLine("  2. List Goals");
                Console.WriteLine("  3. Save Goals");
                Console.WriteLine("  4. Load Goals");
                Console.WriteLine("  5. Record Event");
                Console.WriteLine("  6. Quit");
                Console.Write("Select a choice from the menu: ");

                string choice = Console.ReadLine()?.Trim() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        manager.CreateGoal();
                        break;

                    case "2":
                        manager.ListGoals();
                        break;

                    case "3":
                        Console.Write("What is the filename for the goal file? ");
                        string saveFile = Console.ReadLine()?.Trim() ?? string.Empty;
                        manager.SaveGoals(saveFile);
                        break;

                    case "4":
                        Console.Write("What is the filename for the goal file? ");
                        string loadFile = Console.ReadLine()?.Trim() ?? string.Empty;
                        manager.LoadGoals(loadFile);
                        break;

                    case "5":
                        manager.RecordEvent();
                        break;

                    case "6":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Please choose a valid option between 1 and 6.");
                        break;
                }
            }
        }
    }
}
