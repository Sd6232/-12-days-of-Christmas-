

namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            int day = 3;
            Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me {day} {gifts[day - 1]}");

            //For a given input n, output the gift given on that day
            //For a given input n, output all the gifts for a given day
            //E.g.
            //on the 3rd day of Christmas my true love sent to me
            //3 French Hens
            //2 Turtle Doves
            //And a partridge in a pear tree
            //Create the full lyrics from the 1st day to the 12th and output them on screen


            // Extension
            //Create a game so that the program asks the user which day a given gift is from and keep going until all the correct presents have been guessed
            //Create a scoring system so that if the person guesses all right first time, they get a perfect score, but it penalises them each time they get a guess wrong
            //Adapt your program so that the user has a choice at the start of which task they would like to do
            
        Console.WriteLine("Enter day>>>");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n == 1)
            {
                Console.WriteLine($"On day {n} of Christmas my true love sent to me a {gifts[n - 1]}");
            }
            else
            {
                Console.WriteLine($"On day {n} of Christmas my true love sent to me {n} {gifts[n - 1]}");
            }

            Console.WriteLine();

             Console.WriteLine($"On day {n} of Christmas my true love sent to me");
            for (int i = n; i >= 1; i--)
            {
                if (i == 1 && n > 1)
                {
                    Console.WriteLine($"And a {gifts[0]}");
                }
                else if (i == 1)
                {
                    Console.WriteLine($"A {gifts[0]}");
                }
                else
                {
                    Console.WriteLine($"{i} {gifts[i - 1]}");
                }
            }
            for (int day = 1; day <= 12; day++)
            {
                Console.WriteLine($"On day {day} of Christmas my true love sent to me");
                for (int i = day; i >= 1; i--)
                {
                    if (i == 1 && day > 1)
                    {
                        Console.WriteLine($"And a {gifts[0]}");
                    }
                    else if (i == 1)
                    {
                        Console.WriteLine($"A {gifts[0]}");
                    }
                    else
                    {
                        Console.WriteLine($"{i} {gifts[i - 1]}");
                    }
                }
                Console.WriteLine();
            }
        

        }
    }
}
