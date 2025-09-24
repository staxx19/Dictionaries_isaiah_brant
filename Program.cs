using System;
using System.Collections.Generic;
using System.Collections;

namespace Dictionaries_isaiah_brant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a Dictionary where the key is an integer and the value is a string
            Dictionary<int, string> topGames = new Dictionary<int, string>();

            // Add some key-value pairs to the dictionary
            topGames.Add(1, "Tiny Tinas wonderlands");
            topGames.Add(2, "CS:GO");
            topGames.Add(3, "Halo 3");
            topGames.Add(4, "Elden Ring");
            topGames.Add(5, "Sonic Adventures 2");
            topGames.Add(6, "Kirby Airride");
            topGames.Add(7, "Donkey Kong 64");
            topGames.Add(8, "Runscape");
            topGames.Add(9, "GTA: San Andreas");
            topGames.Add(10, "Valorant");

            // Iterate through each key-value pair in the dictionary and print them
            foreach (KeyValuePair<int, string> kvp in topGames)
            {
                Console.WriteLine($"Key: {kvp.Key},Value: {kvp.Value}");
            }

            // Check if the dictionary contains the key 1
            if (topGames.ContainsKey(1))
            {
                // If key 1 exists, print the associated game
                Console.WriteLine($"My favorite game is: {topGames[1]}");
            }

            // Initialize a string variable to hold the result of TryGetValue
            string result = "";

            // Try to get the value for key 11, which doesn't exist in the dictionary
            topGames.TryGetValue(11, out result);

            // Check if the result is not empty (meaning the key was found)
            if (result != "")
            {
                Console.WriteLine(result);
            }
            else
            {
                // Since key 11 does not exist, print this message
                Console.WriteLine("there is no game in the eleventh position.");
            }

            // Check if key 5 exists in the dictionary
            if (topGames.ContainsKey(5))
            {
                // Update the value for key 5 to a new game title
                topGames[5] = "Rocket League";
            }

            // Print the updated value for key 5
            Console.WriteLine(topGames[5]);

            // Create a Hashtable and initialize it using the Dictionary 'topGames'
            Hashtable hashtable = new Hashtable(topGames);

            // Retrieve the value associated with key 1 from the Hashtable and cast it to string
            string favGame = (string)hashtable[1];

            // Print the favorite game retrieved from the Hashtable
            Console.WriteLine($"Favorite Game: {favGame}");

            // Create another Hashtable to store US states and their capitals
            Hashtable capitals = new Hashtable()
            {
                 { "Oklahoma", "Oklahoma City" },
                 { "New York", "Albany" },
                 { "Texas", "Austin" },
                 { "Ohuo", "Colombus" }  // Note: There are typos here (should be Ohio and Columbus)
            };

            // Iterate through the capitals Hashtable and print each key-value pair
            foreach (DictionaryEntry kvp in capitals)
            {
                Console.WriteLine($"key: {kvp.Key}, value: {kvp.Value}");
            }

            // Clear all elements from the capitals Hashtable
            capitals.Clear();
        }
    }
}