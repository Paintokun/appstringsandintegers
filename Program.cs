using System;
using System.Collections.Generic;

namespace StringsAndIntegersAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            //first we need a list of random numbers
            List<int> numbers = new List<int>() { 20, 50, 100, 7, 0, 13 };

            // Giving the prompt to the user
            Console.WriteLine("Pick a number and I’ll divide every number in my list by it.");
            Console.Write("Enter a number: ");

            // grabbing whatever the user typed
            string userInput = Console.ReadLine();

            try
            {
                // trying to convert what they typed into an integer
                int divisor = Convert.ToInt32(userInput);

                Console.WriteLine("\n--- Results ---");

                // looping through each number in the list
                foreach (int n in numbers)
                {
                    // dividing each number by the user’s number and printing it
                    // if divisor is 0, this is where it will throw DivideByZeroException
                    int result = n / divisor;

                    Console.WriteLine($"{n} / {divisor} = {result}");
                }
            }
            catch (FormatException ex)
            {
                // this happens when they type letters or something that can't turn into an int
                Console.WriteLine("\nNahhh that’s not a number");
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (DivideByZeroException ex)
            {
                // this happens when they enter 0 (because dividing by 0 is illegal in math land)
                Console.WriteLine("\nBro you entered 0  you can’t divide by 0.");
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                // backup catch just in case something else weird happens
                Console.WriteLine("\nSomething else went wrong (idk what you did but it worked).");
                Console.WriteLine("Error: " + ex.Message);
            }

            // requirement: message OUTSIDE of try/catch to prove the program keeps going
            Console.WriteLine("\n We made it past the try/catch block. Program is still alive.");

            // keeping the console open so it doesn't insta-close
            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
