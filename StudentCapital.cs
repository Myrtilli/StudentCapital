namespace StudentLaptop;

using System;
using System.Collections.Generic;
using System.Linq;

public struct Laptop
{
    public int Price;
    public int Gains;

    public Laptop(int price, int gains)
    {
        Price = price;
        Gains = gains;
    }

    public override readonly string ToString() => $"(Price: {Price}, Gains: {Gains})";
}

public static class StudentCapital
{
    private static int ReadIntInput(string prompt, int min = 1)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value) || value < min)
        {
            Console.WriteLine($"Something is wrong. Try again min value = {min}.");
            Console.Write(prompt);
        }
        return value;
    }

    private static Laptop? SelectLaptop(int C, List<Laptop> laptops)
    {
        Laptop? bestLaptop = null;

        foreach (var laptop in laptops)
        {
            if (laptop.Price <= C)
            {
                return laptop;
            }
        }
        return bestLaptop;
    }
    public static void Main(string[] args)
    {
        Console.WriteLine("---Summerjob Simulation---");

        int C = ReadIntInput("Type in start capital C: ");
        int N = ReadIntInput("Type in amount of Laptops which could be fixed by the end of a summer N: ");

        List<Laptop> laptops = new();
        int K = ReadIntInput("Type in amount of Laptops in the area K: ");


        for (int i = 0; i < K; i++)
        {
            Console.WriteLine($"\n--- Laptop {i + 1} ---");
            int price = ReadIntInput("Type in price of a laptop: ");
            int gains = ReadIntInput("Type in gains of a laptop: ");
            laptops.Add(new Laptop(price, gains));
        }

        Console.WriteLine($"\nStart Capital C: {C}");
        Console.WriteLine($"Amount of Laptops in the area K: {K}");
        Console.WriteLine("List of Laptops:");
        for (int i = 0; i < laptops.Count; i++)
        {
            Console.WriteLine($"- {i + 1}. {laptops[i]}: {laptops[i]}");
        }

        laptops = laptops.OrderByDescending(p => p.Gains).ToList();

        Console.WriteLine($"\n--- Start of summerjob ---");
        int AmountOfFixedLaptops = 0;

        while (AmountOfFixedLaptops < N)
        {
            Console.WriteLine($"\nLaptop {AmountOfFixedLaptops + 1}. Capital: {C}");

            Laptop? target = SelectLaptop(C, laptops);

            if (target.HasValue)
            {
                Laptop CurrentTarget = target.Value;
                Console.WriteLine($"Chosen laptop: {CurrentTarget}");

                C += CurrentTarget.Gains;
                Console.WriteLine($"Capital was increased: +{CurrentTarget.Gains} (Gains)");
                Console.WriteLine($"Capital is now: {C}");

                laptops.Remove(CurrentTarget);
                Console.WriteLine($"Laptop now is fixed and sold. This laptop can no longer can be bought");

                AmountOfFixedLaptops++;

                if (!laptops.Any(l => l.Price <= C))
                {
                    Console.WriteLine("\nThere is no available laptops to be fixed");
                    break;
                }
            }
            else
            {
                Console.WriteLine("\nThere is no available laptops to be fixed");
                break;
            }
        }

        if (AmountOfFixedLaptops == N)
        {
            Console.WriteLine("\nSummer is over. You have fixed max amount of laptops N");
        }

        Console.WriteLine($"\nCapital at the end of the summer C: {C}");
    }
}
