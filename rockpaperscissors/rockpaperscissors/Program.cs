using System;

class Program
{

    static void Main(string[] args)
    {
        Random random = new Random();

        string[] botchoices = {"rock", "paper", "scissors"};

        int wins = 0;
        int losses = 0;
        int draws = 0;
        int games = 0;

        while (true)
        {

            Console.WriteLine("""
                Rock Paper Scissors:
                1. Play
                2. Stats
                3. Quit
                """);

            string userchoice = Console.ReadLine().Trim();

            if (userchoice == "1")
            {
                Game(random, botchoices, ref wins, ref draws, ref losses, ref games);
            }
            else if (userchoice == "2")
            {
                Stats(wins, draws, losses, games);
            }
            else if (userchoice == "3")
            {
                break;
            }
            else
            {
                Console.WriteLine("\nError, retry.");
            }

        }

    }
    static void Game(Random r, string[] botch, ref int win, ref int draw, ref int lose, ref int game)
    {

        int index = r.Next(botch.Length);

        string botchoice = botch[index];

        Console.WriteLine("\nChoose between rock, paper or scissors");

        string userchoice = Console.ReadLine().ToLower().Trim();
        
        switch (botchoice, userchoice)
        {
            case ("rock", "rock"):

                Console.WriteLine($"It's a draw, bot chose {botchoice}, player chose {userchoice}");

                draw++;
                game++;

                break;

            case ("rock", "paper"):

                Console.WriteLine($"\nPlayer wins! bot chose {botchoice}, player chose {userchoice}");

                win++;
                game++;

                break;

            case ("rock", "scissors"):

                Console.WriteLine($"\nBot wins! bot chose {botchoice}, player chose {userchoice}");

                lose++;
                game++;

                break;

            case ("paper", "rock"):

                Console.WriteLine($"\nBot wins! bot chose {botchoice}, player chose {userchoice}");

                lose++;
                game++;

                break;

            case ("paper", "paper"):

                Console.WriteLine($"\nIt's a draw bot chose {botchoice}, player chose {userchoice}");

                draw++;
                game++;

                break;

            case ("paper", "scissors"):

                Console.WriteLine($"\nPlayer wins! bot chose {botchoice}, player chose {userchoice}");

                win++;
                game++;

                break;

            case ("scissors", "rock"):

                Console.WriteLine($"\nPlayer wins! bot chose {botchoice}, player chose {userchoice}");

                win++;
                game++;

                break;

            case ("scissors", "paper"):

                Console.WriteLine($"\nBot wins! bot chose {botchoice}, player chose {userchoice}");

                lose++;
                game++;

                break;

            case ("scissors", "scissors"):

                Console.WriteLine($"\nIt's a draw bot chose {botchoice}, player chose {userchoice}");

                draw++;
                game++;

                break;

            default:

                Console.WriteLine("\nError, retry");

                break;
        }

    }
    static void Stats(int win, int draw, int lose, int game)
    {
        double winrate;

        if (game > 0)
        {
            winrate = (Convert.ToDouble(win) / Convert.ToDouble(game)) * 100;

        } else
        {
            winrate = 0;
        }

        Console.WriteLine($"""
            === STATS ===
            Game: {game}
            Win: {win}
            Draw: {draw}
            Lose: {lose}
            Winrate: {winrate:F1}%
            """);
    }

}