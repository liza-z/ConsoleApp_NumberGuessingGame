using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_project1
{
    class GuessingGame
    {
        private int min = 1;
        private int max = 100;
        private int attempts = 0;
        private int yourGuess = 0;
        private int maxAttempts = 7;
        private Random random = new();
        private int secretNumber;

        public GuessingGame()
        {
            secretNumber = random.Next(min, max + 1);
        }

        public void StartGame()
        {
            while (yourGuess != secretNumber)
            {
                Console.WriteLine("Guess number! (Enter number form 1 to 100)");
                Console.Write("Enter Number: ");
                string input = Console.ReadLine() ?? string.Empty;

                if (!int.TryParse(input, out yourGuess))
                {
                    Console.WriteLine("Please enter a number (digits only).");
                    continue;
                }
                if (yourGuess < 1 || yourGuess > 100)
                {
                    Console.WriteLine("Please enter valid number.");
                    continue;
                }

                attempts++;

                if (yourGuess < secretNumber)
                {
                    Console.WriteLine("Try a bigger number!");
                }
                else if (yourGuess > secretNumber)
                {
                    Console.WriteLine("Try a smaller number!");
                }
                else
                {
                    Console.WriteLine($"Congratulations! You have guessed a number {secretNumber} with {attempts} attempts.");
                }

                if (attempts == maxAttempts)
                {
                    Console.WriteLine($"Sorry, you have ran out of attempts! Try next time! The number was {secretNumber}.");
                    break;
                }
            }
        }
    }
}
