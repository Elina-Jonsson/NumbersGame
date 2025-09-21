using System.ComponentModel;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace NumbersGame
{
    internal class Program
    {
        // Elina Jonsson .NET25
        // (har lagt mycket kommentarer för min egen skull)
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");
        
            //create object that can generate random number
            Random random = new Random();
           
            // generates a random number between 1 and 20
            int number = random.Next(1, 21);
            //a variable that keeps count of the user's guesses, starts on 0
            int attempts = 0;
            //variable that keeps track on if user gussed correct or not
            bool guessedCorrectly = false;

            //repeats loop as long as user has guessed fewer than 5 times AND has not guessed correct
            while (attempts < 5 && !guessedCorrectly)                    
            {
                Console.Write("Gissa ett tal mellan 1 och 20: ");      //prints out question to user
                string input = Console.ReadLine();                    // reads in users answer

                //converts answer from string(text) to int(number)
                if (int.TryParse(input, out int guess))            
                {
                    // method to check users guesses
                    guessedCorrectly = CheckGuess(guess, number);      
                    attempts++;
                }
                else 
                {
                    //if user types with anything other than numbers
                    Console.WriteLine("Du måste skriva med siffror, försök igen!");
                }
                  
            }
            //if after 5 guesses users number is still not correct 
            if (!guessedCorrectly)                                         
            {
                Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
            }
        }

        //method that recives users guess and correct number
        //checks if users number is correct, too high or too low
        //prints out the right message
        //returns true if guess was correct, false if not 

        static bool CheckGuess(int guess, int correctNumber)                    
        {                                                                      
            if (guess == correctNumber)                                        
            {
                Console.WriteLine("Woho! Du klarade det!");
                return true;
            }
            else if (guess < correctNumber)
            {
                Console.WriteLine("Tyvärr, du gissade för lågt!");
            }
            else
            {
                Console.WriteLine("Tyvärr, du gissade för högt!");
            }
            return false;
        }
    }
}
