using System;
using System.Collections.Generic;

namespace RockPaperScissors
{
    class Program
    {
        static void Main(string[] args)
        {
            Match.play = true;
            Match match = new Match();
            match.Human = new Player("You");
            match.Computer = new Player("PC");

            while (Match.play)
            {
                Match.DisplayGameStats();
                Match.DisplayPlayerStats(match.Human);
                Match.DisplayPlayerStats(match.Computer);
                match.ComputerMakeChoice();
                match.UserMakeChoice();
                match.ProcessResult();
                match.PlayAgainPrompt();

            }

        }
    }
}
