using System;

namespace DiceThrowingSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");

            int numberOfRolls = int.Parse(Console.ReadLine());

            DiceRoller roller = new DiceRoller();
            int[] results = roller.RollDice(numberOfRolls);

            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.\n");

            for (int i = 2; i <= 12; i++)
            {
                int percentage = (int)Math.Round((double)results[i] / numberOfRolls * 100);
                Console.Write($"{i}: ");
                Console.WriteLine(new string('*', percentage));
            }

            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }

    class DiceRoller
    {
        public int[] RollDice(int rolls)
        {
            int[] results = new int[13];
            Random rand = new Random();

            for (int i = 0; i < rolls; i++)
            {
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1, 7);
                results[die1 + die2]++;
            }

            return results;
        }
    }
}
