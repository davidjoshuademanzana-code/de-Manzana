namespace Load_Promo_Transaction
{
    internal class Load
    {
        static void Main(string[] args)
        {
            string promo = "";
            int price = 0;

            while (true)
            {
                Console.WriteLine("\n\nLoad Promo Transaction\n");
                Console.WriteLine("Choose a Network Provider:\n");
                Console.WriteLine("1. TM");
                Console.WriteLine("2. Globe");
                Console.WriteLine("3. Smart");
                Console.WriteLine("4. TNT");
                Console.WriteLine("5. DITO");
                Console.WriteLine("6. GOMO");
                Console.WriteLine("7. Exit\n");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("You have chosen TM.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- EZSurf");
                        Console.WriteLine("- AllDay");
                        Console.WriteLine("- UnliCall");
                        Console.WriteLine("- UnliText\n");
                        Console.Write("\nEnter a Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                    case "2":
                        Console.WriteLine("You have chosen Globe.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- GLSurf");
                        Console.WriteLine("- GLUnli");
                        Console.WriteLine("- UnliCall");
                        Console.WriteLine("- UnliText\n");
                        Console.Write("Enter Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                    case "3":
                        Console.WriteLine("You have chosen Smart.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- SMARTSurf");
                        Console.WriteLine("- SMARTAllDay");
                        Console.WriteLine("- UnliCall");
                        Console.WriteLine("- UnliText\n");
                        Console.Write("Enter Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                    case "4":
                        Console.WriteLine("You have chosen TNT.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- TNTSurf");
                        Console.WriteLine("- TNTAllDay");
                        Console.WriteLine("- UnliCall");
                        Console.WriteLine("- UnliText\n");
                        Console.Write("Enter Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                        break;
                    case "5":
                        Console.WriteLine("You have chosen DITO.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- 30Days");
                        Console.WriteLine("- UNLISurf");
                        Console.WriteLine("- UnliCall");
                        Console.WriteLine("- UnliText\n");
                        Console.Write("Enter Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                        break;
                    case "6":
                        Console.WriteLine("You have chosen GOMO.\n");
                        Console.WriteLine("PROMOS: ");
                        Console.WriteLine("- GOMO99");
                        Console.WriteLine("- GOMO299");
                        Console.WriteLine("- GOMOCallnText\n");
                        Console.Write("Enter Promo: ");
                        promo = Console.ReadLine();
                        Console.Write("Enter Price for Promo: ");
                        price = int.Parse(Console.ReadLine());
                        Console.WriteLine("Your Promo has been loaded.");
                        break;
                    case "7":
                        Console.WriteLine("Exiting the program. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Error: Invalid choice. Please try again.");
                        return;
                }
            }
        }
    }
}

