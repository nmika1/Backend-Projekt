using System;

public class RandomNumber
{
    public void PlayGuessingGame()
    {
        Random random = new Random();
        int target = random.Next(0, 101);
        int guess = -1;
        TryCount tryCount = new TryCount();

        Console.WriteLine("\nGuess the number between 0 and 100!");

        // Main game loop
        while (guess != target)
        {
            Console.Write("Enter your guess: ");


            string? input = Console.ReadLine();

            // Check if input is a number
            if (int.TryParse(input, out guess))
            {
                // Validate range
                if (guess < 0 || guess > 100)
                {
                    Console.WriteLine("INVALID NUMBER!");
                    continue;
                }

                tryCount.Increase(); // Increase attempt count

                // Give feedback
                if (guess > target)
                    Console.WriteLine("Too high!");
                else if (guess < target)
                    Console.WriteLine("Too low!");
                else
                    Console.WriteLine($"You guessed it! Total tries: {tryCount.GetCount()}");
            }
            else
            {
                // Handle invalid input
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }
}