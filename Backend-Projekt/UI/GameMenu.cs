public class GameMenu
{
    // Displays the main menu and listens for user input
    public void Run()
    {
        Console.WriteLine("Hi! This is 'Guess the Number' (range 0-100)");
        Console.WriteLine("To start the game press 'S'. To exit press 'Esc'.");

        // Continuous loop waiting for keyboard input
        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;

            // If 'S' is pressed, start the game
            if (key == ConsoleKey.S)
            {
                new PlayAgain().StartWithRetry();
            }
            // If 'Esc' is pressed, exit the game 
            else if (key == ConsoleKey.Escape)
            {
                Console.WriteLine("\nExiting the game...");
                Environment.Exit(0);
            }
            // Handle any invalid key presses
            else
            {
                Console.WriteLine("\nInvalid key pressed. Try again.");
            }
        }
    }
}