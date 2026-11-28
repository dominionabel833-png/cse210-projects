using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Exceeding Requirements Comment:
        // Added input validation for menu choices and a custom exit message.
        // Uses ~|~ as a custom delimiter to safely store entries without breaking on commas or quotes.

        Journal theJournal = new Journal();
        
        // List of prompts (exceeding requirement of 5 prompts)
        List<string> prompts = new List<string>()
        {
            "Who was the most interesting person I interacted with today?",
            "What was the best part of my day?",
            "How did I see the hand of the Lord in my life today?",
            "What was the strongest emotion I felt today?",
            "If I had one thing I could do over today, what would it be?",
            "What was something unexpected that made me smile today?"
        };

        Random random = new Random();
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("Please choose one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");

            string response = Console.ReadLine();
            
            if (!int.TryParse(response, out choice))
            {
                Console.WriteLine("Invalid choice. Please enter a number from 1 to 5.\n");
                continue;
            }

            if (choice == 1)
            {
                // Select a random prompt
                int promptIndex = random.Next(prompts.Count);
                string prompt = prompts[promptIndex];

                Console.WriteLine($"\nPrompt: {prompt}");
                Console.Write("> ");
                string entryText = Console.ReadLine();

                string dateText = DateTime.Now.ToShortDateString();

                Entry newEntry = new Entry();
                newEntry._date = dateText;
                newEntry._promptText = prompt;
                newEntry._entryText = entryText;

                theJournal.AddEntry(newEntry);
                Console.WriteLine("Entry recorded!\n");
            }
            else if (choice == 2)
            {
                Console.WriteLine("\n--- Journal Entries ---");
                theJournal.DisplayAll();
            }
            else if (choice == 3)
            {
                Console.Write("What is the filename? ");
                string filename = Console.ReadLine();
                theJournal.LoadFromFile(filename);
                Console.WriteLine("Journal loaded successfully!\n");
            }
            else if (choice == 4)
            {
                Console.Write("What is the filename? ");
                string filename = Console.ReadLine();
                theJournal.SaveToFile(filename);
                Console.WriteLine("Journal saved successfully!\n");
            }
            else if (choice == 5)
            {
                Console.WriteLine("Thank you for using the Journal Program. Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option. Please choose a number between 1 and 5.\n");
            }
        }
    }
}