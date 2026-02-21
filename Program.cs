using System;

namespace GuessNumber
{
    class Program
    {
        static void Main()
        {
            Console.Clear();
            int userNum = GetUserNumber();
            int randomNum = GenerateRandomNumber();
            GuessNumber(userNum, randomNum);
        }

        private static void GuessNumber(int userNum, int randomNum)
        {
            int count = 0;
            while (true)
            {
                if (userNum > randomNum)
                {
                    Console.WriteLine($"Guess: {userNum}");
                    Console.WriteLine($"{userNum} is too high!");
                    count += 1;
                    userNum = GetUserNumber();
                }
                else if (userNum < randomNum)
                {
                    Console.WriteLine($"Guess: {userNum}");
                    Console.WriteLine($"{userNum} is too low!");
                    count += 1;
                    userNum = GetUserNumber();
                }
                else if (userNum == randomNum)
                {
                    PlayAgain(count);
                }
            }
        }

        private static void PlayAgain(int count)
        {
            Console.WriteLine("You win! (*^_^*)");
            Console.WriteLine($"Round: {count}");
            Console.WriteLine("Would you play again? (Y/N)");
            var playagain = Console.ReadLine().ToUpper();

            if (playagain == "Y")
            {
                Console.Clear();
                Main();
            }
             else if (playagain == "N")
            {
                Console.WriteLine("Thanks for playing! See you next time!");
                Environment.Exit(0);
            }
             else
            {
                Console.WriteLine("Invalid input. Please enter Y or N.");
                PlayAgain(count);
            }
        }

        static int GetUserNumber()
        {
            Console.WriteLine("Guess a number between 1 - 100:");
            var userNum = Convert.ToInt32(Console.ReadLine());
            return userNum;
        }

        static int GenerateRandomNumber()
        {
            Random random = new Random();
            int generatedeRandomNumber = random.Next(1, 101);
            return generatedeRandomNumber;
        }
    }
}
