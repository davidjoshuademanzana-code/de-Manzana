using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LoadTransactionNetwork
{
    public class LoadNetwork
    {
        public string Name { get; set; }
        public List<string> Promos { get; set; }

        public LoadNetwork(string name, List<string> promos)
        {
            Name = name;
            Promos = promos;
        }

        public void DisplayPromos()
        {
            Console.WriteLine("PROMOS:");

            foreach (var promo in Promos)
            {
                Console.WriteLine($"You have chosen {Name}.\n");
                Console.WriteLine($"- {promo}");
            }

            Console.WriteLine();
        }
    }
}
