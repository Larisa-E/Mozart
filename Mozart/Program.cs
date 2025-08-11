using System;

namespace Mozart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Mozart's Musikalisches Würfelspiel!");
            string instrument = ChooseInstrument();

            Console.WriteLine($"\nComposing a Viennese waltz with the {instrument}...\n");

            MinuetComposer.PlayMinuet(instrument);
            TrioComposer.PlayTrio(instrument);

            Console.WriteLine("\nWaltz complete!");
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }

        static string ChooseInstrument()
        {
            Console.WriteLine("Choose an instrument:");
            for (int i = 0; i < Instruments.All.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {Instruments.All[i]}");
            }

            int choice;
            while (true)
            {
                Console.Write("Enter number (1-4): ");
                if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 4)
                    break;
                Console.WriteLine("Invalid input. Try again.");
            }
            return Instruments.All[choice - 1];
        }
    }
}
