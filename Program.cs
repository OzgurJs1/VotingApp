using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Kullanıcılar ve oylar için veri yapıları
    static Dictionary<string, bool> registeredUsers = new Dictionary<string, bool>();
    static Dictionary<string, int> votes = new Dictionary<string, int>();

    // Önceden belirlenmiş kategoriler
    static List<string> categories = new List<string>
    {
        "Movie Categories",
        "Tech Stack Categories",
        "Sports Categories"
    };

    static void Main()
    {
        Console.WriteLine("=== Welcome to the Voting Application ===\n");

        // Oylama döngüsü
        bool continueVoting = true;
        while (continueVoting)
        {
            Console.WriteLine("Enter your username:");
            string username = Console.ReadLine();

            // Kullanıcı kayıt kontrolü
            if (!registeredUsers.ContainsKey(username))
            {
                Console.WriteLine("User not registered. Do you want to register? (Y/N)");
                string registerChoice = Console.ReadLine().ToUpper();
                if (registerChoice == "Y")
                {
                    registeredUsers[username] = true;
                    Console.WriteLine("Registration successful! You can continue voting.\n");
                }
                else
                {
                    Console.WriteLine("Exiting voting.\n");
                    continue;
                }
            }

            // Kategorileri listele
            Console.WriteLine("\nCategories you can vote for:");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.WriteLine("\nEnter the number of the category you want to vote for:");
            int choice;
            bool validChoice = int.TryParse(Console.ReadLine(), out choice);

            // Geçerli seçim kontrolü
            if (!validChoice || choice < 1 || choice > categories.Count)
            {
                Console.WriteLine("Invalid choice! Please try again.\n");
                continue;
            }

            string selectedCategory = categories[choice - 1];

            // Oy sayısını güncelle
            if (votes.ContainsKey(selectedCategory))
                votes[selectedCategory]++;
            else
                votes[selectedCategory] = 1;

            Console.WriteLine($"Your vote has been recorded for '{selectedCategory}'.\n");

            Console.WriteLine("Will another user vote? (Y/N)");
            string continueChoice = Console.ReadLine().ToUpper();
            if (continueChoice != "Y")
                continueVoting = false;
        }

        // Sonuçları göster
        Console.WriteLine("\n=== Voting Results ===");
        int totalVotes = votes.Values.Sum();

        if (totalVotes == 0)
        {
            Console.WriteLine("No votes have been cast yet.");
        }
        else
        {
            foreach (var category in categories)
            {
                int categoryVotes = votes.ContainsKey(category) ? votes[category] : 0;
                double percentage = ((double)categoryVotes / totalVotes) * 100;
                Console.WriteLine($"{category}: {categoryVotes} votes ({percentage:F2}%)");
            }
        }

        Console.WriteLine("\nApplication terminated. Thank you!");
    }
}
