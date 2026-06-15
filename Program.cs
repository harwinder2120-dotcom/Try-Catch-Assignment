using System;

namespace AgeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Tell the user what the program does
            Console.WriteLine("Welcome! This program will calculate the year you were born.");

            // Ask the user for their age
            Console.Write("Please enter your age: ");

            try
            {
                // Read the user's input as a string
                string input = Console.ReadLine();

                // Convert the input to an integer (this may throw an exception)
                int age = Convert.ToInt32(input);

                // Check for zero or negative numbers
                if (age <= 0)
                {
                    // Throw a custom exception to be caught below
                    throw new ArgumentOutOfRangeException("Age must be greater than zero.");
                }

                // Calculate the birth year using the current year
                int currentYear = DateTime.Now.Year;
                int birthYear = currentYear - age;

                // Display the result to the user
                Console.WriteLine($"You were born in {birthYear}.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // Handles zero or negative age values
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (FormatException)
            {
                // Handles non-numeric input
                Console.WriteLine("Error: Please enter a valid number for your age.");
            }
            catch (Exception)
            {
                // Handles any other unexpected errors
                Console.WriteLine("An unexpected error occurred. Please try again.");
            }

            // Pause the console so the user can read the output
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
