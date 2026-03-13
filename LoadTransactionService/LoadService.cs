using System;
using System.Collections.Generic;
using System.Text;
using LoadTransactionNetwork;

namespace LoadTransactionService
{
    public class LoadService
    {
        public List<LoadNetwork> providers = new List<LoadNetwork>()
        {
            new LoadNetwork("TM", new List<string>{ "EZSurf", "AllDay", "UnliCall", "UnliText" }),
            new LoadNetwork("Globe", new List<string>{ "GLSurf", "GLUnli", "UnliCall", "UnliText" }),
            new LoadNetwork("Smart", new List<string>{ "SMARTSurf", "SMARTAllDay", "UnliCall", "UnliText" }),
            new LoadNetwork("TNT", new List<string>{ "TNTSurf", "TNTAllDay", "UnliCall", "UnliText" }),
            new LoadNetwork("DITO", new List<string>{ "30Days", "UNLISurf", "UnliCall", "UnliText" }),
            new LoadNetwork("GOMO", new List<string>{ "GOMO99", "GOMO299", "GOMOCallnText" })
        };

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\nLoad Promo Transaction\n");

                for (int i = 0; i < providers.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + providers[i].Name);
                }

                Console.WriteLine("7. Exit");

                Console.Write("\nEnter choice: ");
                string input = Console.ReadLine();

                if (input == "7")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                int choice;

                if (int.TryParse(input, out choice) && choice >= 1 && choice <= providers.Count)
                {
                    var provider = providers[choice - 1];

                    provider.DisplayPromos();

                    Console.Write("Enter Promo: ");
                    string promo = Console.ReadLine();

                    Console.Write("Enter Price: ");
                    int price = int.Parse(Console.ReadLine());

                    Console.WriteLine("\nLoaded " + promo + " for ₱" + price);
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }
    }
}
