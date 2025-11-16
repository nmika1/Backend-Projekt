public class PlayAgain
{
    // Handles the "play again" loop for the game
    public void StartWithRetry()
    {
        while (true)
        {
            // Start a new game each time
            new GameStarter().Start();

            // Ask the user if they want to play again
            Console.Write("\nDo you want to play again? (Y/N): ");
            string answer = Console.ReadLine()?.Trim().ToUpper() ?? "N";

            // If the answer is not "Y", exit the program completely
            if (answer != "Y")
            {
                Console.WriteLine("\nExiting the game...");
                Environment.Exit(0); // Fully closes the console and program
            }
        }
    }
}