using System;
class Program
{
    static void Main(string[] args)
    {
        const string CapturePokemon = "Capture Pokemon selected.";
        const string ShowAttackPokemon = "Show Attack Pokemon selected.";
        const string Combat = "Combat selected.";
        const string Exit = "Exiting the program.";
        const string InvalidOption = "Invalid option. Please try again.";
        const string WelcomeMessage = """
            **********************************************************
               Welcome to the Pokemon Program Trainer: {0}  
            **********************************************************

            """;
        const string CaptureInfo = "Select a Pokemon to capture: \n {0}";
        const string SelectAttackInfo = "Select a Pokemon to show its attack:\n {0}";
        const string FormatException = "Input was not in a correct format. Please enter a number.";
        const string CaptureSuccess = "You have successfully captured the Pokemon {0}!";
        const string CombatStart = "The combat has started!";

        string trainerName = "Ash Ketchum";
        string pokemonList = "1 - Pikachu \n "
            + "2 - Bulbasaur "
            + "\n 3 - Charmander";

        int op;

        Console.WriteLine(WelcomeMessage, trainerName);
        do
        {
            do
            {
                menu();

            } while (!int.TryParse(Console.ReadLine(), out op));


            switch (op)
            {
                case 1:
                    Console.WriteLine(CapturePokemon);
                    Console.WriteLine(CaptureInfo, pokemonList);
                    int pokemonToCapture = Convert.ToInt32(Console.ReadLine());

                    string capturedPokemon = pokemonToCapture switch
                    {
                        1 => "Pikachu",
                        2 => "Bulbasaur",
                        3 => "Charmander",
                        _ => "an unknown Pokemon"
                    };

                    Console.WriteLine(CaptureSuccess, capturedPokemon);
                    Console.ReadKey(); // Espera que premis una tecla
                    break;
                case 2:
                    Console.WriteLine(ShowAttackPokemon);
                    Console.WriteLine(SelectAttackInfo, pokemonList);

                    try
                    {
                        int pokemonChoice = Convert.ToInt32(Console.ReadLine());

                        string attackPokemon = pokemonChoice switch
                        {
                            1 => "Pikachu uses Thunderbolt!",
                            2 => "Bulbasaur uses Vine Whip!",
                            3 => "Charmander uses Flamethrower!",
                            _ => "Invalid Pokemon selection."
                        };
                        Console.WriteLine(attackPokemon);

                    }
                    catch(FormatException)
                    {
                        Console.WriteLine(FormatException);
                    }

                    break;
                case 3:
                    Console.WriteLine(Combat);
                    Console.WriteLine(CombatStart);
                    for(int i = 1;i < 4; i++)
                    {
                        Console.WriteLine($"Countdown: {i}");
                        Thread.Sleep(1000);
                    }
                    Console.WriteLine("Pikachu Wins!");

                    // Call combat method here
                    break;
                case 0:
                    Console.WriteLine(Exit);
                    break;
                default:
                    Console.WriteLine(InvalidOption);
                    break;
            }

        } while (op != 0);
    }

    static void menu()
    {
        const string MenuOptions = """
            Please select an option:
            1. Capture Pokemon
            2. Show Attack Pokemon
            3. Combat
            0. Exit
            """;
        Console.WriteLine(MenuOptions);
    }
}