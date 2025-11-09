using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissors
{
    public enum MatchResults
    {
        Win,
        Lose,
        Draw
    }
    public class Match
    {
        public static List<MatchResults> GameResults = new List<MatchResults>();
        public Player Human { get; set; }
        public Player Computer { get; set; }

        public static bool play { get; set; }

        public Match()
        {
            StartMatchPrompt();
        }

        private void StartMatchPrompt()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Lets play rock, paper scissors!\r\n");
            Console.ResetColor();
        }

        public void ComputerMakeChoice()
        {
            Random Choice = new Random();
            Computer.Selection = Selection.GetEnum(Choice.Next(0, 3).ToString());
        }

        public void UserMakeChoice()
        {

            Enum.GetNames(typeof(Options))
                .ToList()
                .ForEach(x =>
                {
                    if (x != "Undefined")
                    {
                        Console.WriteLine($"{(int)Enum.Parse(typeof(Options), x)}.{x}");
                    }

                });
            Console.WriteLine("\r\nEnter a number 0-2 to make a selection: ");

            string userSelection = Console.ReadLine();

            if (Selection.ValidValue(userSelection))
            {
                Human.Selection = Selection.GetEnum(userSelection);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Input {userSelection} is not valid.\r\n");
                Console.ResetColor();
                UserMakeChoice();
            }
        }

        public void PlayAgainPrompt()
        {
            Console.WriteLine("\r\nPlay again? Y/N");
            if (Console.ReadLine().ToUpper() == "N")
            {
                Match.play = false;
            }
            else
            {
                Console.Clear();
            }
        }

        public void ProcessResult()
        {
            if (Computer.Weakness == Human.Selection)
            {
                ProcessHumanWinResult();
            }
            else if (Computer.Selection == Human.Selection)
            {
                ProcessDrawResult();
                
            }
            else if(Computer.Selection == Human.Weakness)
            {
                ProcessHumanLossResult();
            }
        }

        public void ProcessHumanWinResult()
        {
            GameResults.Add(MatchResults.Win);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Computer chose {Computer.Selection}. You win!");
            Console.ResetColor();
        }

        public void ProcessHumanLossResult()
        {
            GameResults.Add(MatchResults.Lose);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Computer chose {Computer.Selection}. You lose!");
            Console.ResetColor();
        }

        public void ProcessDrawResult()
        {
            GameResults.Add(MatchResults.Draw);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Computer chose {Computer.Selection}. It's a draw!");
            Console.ResetColor();
        }

        public static void DisplayGameStats()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            int wins = GameResults.Where(x => x == MatchResults.Win).Count();
            int losses = GameResults.Where(x => x == MatchResults.Lose).Count();
            int draws = GameResults.Where(x => x == MatchResults.Draw).Count();
            Console.WriteLine("========================Game Statistics========================");
            Console.WriteLine($"\r\nTotal Games Played: {GameResults.Count}\r\nWins: {wins}\r\nLosses: {losses}\r\nDraws: {draws}\r\n");
            Console.WriteLine("===============================================================");
            Console.ResetColor();
        }

        public static void DisplayPlayerStats(Player player)
        {
            if (player.Selections.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"========================Choices by {player.Name}========================");
                var selectionGroups = player.Selections
                                            .GroupBy(x => x)
                                            .Select(group => new { Selection = group.Key, Count = group.Count() })
                                            .ToList();
                foreach (var group in selectionGroups)
                {
                    Console.WriteLine($"{group.Selection}: {group.Count}");
                }
                Console.WriteLine("===============================================================");
                Console.ResetColor();
            }
        }
    }
}
