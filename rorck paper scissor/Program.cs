

using System;

internal class Program
{
    private static void Main(string[] args)
    {
        var random = new Random();
        bool playAgain = true;

        while (playAgain)
        {
            string player = string.Empty;
            string computer = string.Empty;

            while (player != "SCISSORS" && player != "ROCK" && player != "PAPER")
            {
                Console.WriteLine("ENTER ROCK, PAPER, OR SCISSORS:");
                player = Console.ReadLine() ?? string.Empty;
                player = player.Trim().ToUpperInvariant();
            }

            switch (random.Next(1, 4))
            {
                case 1:
                    computer = "SCISSORS";
                    break;
                case 2:
                    computer = "ROCK";
                    break;
                case 3:
                    computer = "PAPER";
                    break;
            }

            Console.WriteLine($"Player: {player}");
            Console.WriteLine($"Computer: {computer}");

            switch (player)
            {
                case "ROCK":
                    if (computer == "ROCK")
                    {
                        Console.WriteLine("It is a draw");
                    }
                    else if (computer == "PAPER")
                    {
                        Console.WriteLine("You lose");
                    }
                    else
                    {
                        Console.WriteLine("You win");
                    }
                    break;

                case "SCISSORS":
                    if (computer == "SCISSORS")
                    {
                        Console.WriteLine("It is a draw");
                    }
                    else if (computer == "ROCK")
                    {
                        Console.WriteLine("You lose");
                    }
                    else
                    {
                        Console.WriteLine("You win");
                    }
                    break;

                case "PAPER":
                    if (computer == "PAPER")
                    {
                        Console.WriteLine("It is a draw");
                    }
                    else if (computer == "SCISSORS")
                    {
                        Console.WriteLine("You lose");
                    }
                    else
                    {
                        Console.WriteLine("You win");
                    }
                    break;
            }

            Console.WriteLine("Play again? (Y/N)");
            var answer = Console.ReadLine() ?? string.Empty;
            answer = answer.Trim().ToUpperInvariant();
            playAgain = answer == "Y" || answer == "YES";
        }

        Console.WriteLine("Thanks for playing. Press any key to exit...");
        Console.ReadKey();
    }
}
