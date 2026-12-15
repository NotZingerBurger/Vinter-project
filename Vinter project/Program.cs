// Create a list for the diff choices
// Varible int to store money, wins, loses or draws
// Show player introduction when running program with the goals of the game console.writeline
// While loop-------------------------------------------------------------------
// Displays the diff choices from the list 
// Player choose their choice
// Computer generates its choice
// If player win it gets stored and player also get money
// else if player lose or draw , it gets stored and draw equals a coin flip 50/50


// private/public are used to prevent unwanted access from other classes so users cant change certain values to exploit the game.



// ----------------------------------------------------------------
// Start with player getting a introduction how the game works 
// Ask player pick based on the choices
// Computer picks it move after player picked
// Result shows and the choices compares to decide who win.
// if player wins they get money.
// Saves the result as a record and shows the player a play again
// ----------------------------------------------------------------



//class Game
class Game
{
// A array for the choices of index Rock[0], Papper[1], Sicssors[2]
private static string[] choice = ["Rock","Papper", "Sicssors"];

// Game varibles
private static int money = 0;
private static int wins = 0;
private static int loses = 0;
private static int draws = 0;

// Main method
public static void Main()
    {
     ShowIntroduction();

        while (true)
    {
        ShowChoices();

        int player = GetPlayerChoice();
        int computer = GetComputerChoice(player);

        CheckWinner(player, computer);
        ShowStats();

    }
}

// Introduction 
private static void ShowIntroduction()
    {
        Thread.Sleep(500);
        Console.WriteLine("Welcome to rigged rock, papper sicssors!");
        Console.WriteLine();
        Thread.Sleep(100);
        Console.WriteLine("GOAL: Win against the bot and earn money");
        Console.WriteLine();
        Console.WriteLine("Goodluck!");
        Thread.Sleep(100);
        Console.WriteLine(":]");
        Console.WriteLine();
    }

// Print out the move choices
private static void ShowChoices()
    {
        Console.WriteLine("Choose your move: ");

    for (int i = 0; i < choice.Length; i++)
    {
        Console.WriteLine(i + " = " + choice[i]);
    }

    int random = Random.Shared.Next(choice.Length);
    // Console.WriteLine(choice[random]);
    // Console.ReadLine();

    }

// Player Choice function
private static int GetPlayerChoice()
    {
        int player = 0;

        while (true)
        {
           Console.WriteLine();
           Console.WriteLine("Your Choice: ");

           string Playerinput = Console.ReadLine();
           bool input = int.TryParse(Playerinput, out player);

           if (input == false || player < 0 || player > 2 )
            {
                Console.WriteLine("Invalid number!");
            } 

            else
            {
                return player;
            }
        }
    }

// Computers choice function
    private static int GetComputerChoice(int player)
    {
        int chance = Random.Shared.Next(100);

        if (chance > 20)
        {
            int computer = player + 1;

            if (computer > 2)
            {
                computer = 0;
            }
            
            return computer;
        }

        else
        {
            return Random.Shared.Next(choice.Length);
        }

    }

// Winnercheck function
    private static void CheckWinner(int player, int computer)
    {   
        // Console sends both results
        Console.WriteLine($"Player: {choice[player]}");
        Console.WriteLine($"Computer: {choice[computer]}");

        if (player == computer)
        {
            Console.WriteLine("Draw!");
            ++draws;
            Coinflip();
        }

        else if (player == 0 && computer == 2)
        {
            Console.WriteLine("You Won!");
            wins++;
        }

        else if (player == 1 && computer == 0 )
        {
            Console.WriteLine();
        }
        else if (player == 2 && computer == 1)
        {
            Console.WriteLine();
        }


    }

    private static void Coinflip()
    {
        Console.WriteLine("Flipping coin...");
        Thread.Sleep(1000);

        int coin = Random.Shared.Next(3);

        if(coin == 0) {
            Console.WriteLine("You won the 50/50!");
            wins++;
            money++;
            
        }

        else
        {
            Console.WriteLine("You lost the 50/50!");
            loses++;
        }
    }

    private static void ShowStats()
    {
        Thread.Sleep(1000);
        Console.Clear();
        Console.WriteLine($"Money: {money}");
        Console.WriteLine($"Wins: {wins}");
        Console.WriteLine($"Loses: {loses}");   
        Console.WriteLine($"Draws: {draws}");

    }


}







