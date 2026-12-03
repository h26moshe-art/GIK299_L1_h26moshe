using System;
using System.Globalization;

namespace GIK299_L1_h26moshe;

class Program
{
    static void Main(string[] args)
    {
        // Här börjar programmet (ersätter "Hello, World!")
        bool keepRunning = true;
        while (keepRunning)
        {
            Console.WriteLine();
            Console.WriteLine("=== Wind chill-kalkylator ===");
            Console.WriteLine("1. Beräkna Wind chill-faktor");
            Console.WriteLine("2. Avsluta");
            Console.Write("Välj ett alternativ (1-2): ");

            string? choice = Console.ReadLine();

            // Hanterar användarens menyval (1 för beräkning, 2 för att avsluta)
            switch (choice)
            {
                case "1":
                    CalculateWindChill();
                    break;

                case "2":
                    Console.WriteLine("\nTack för att du använde Wind chill-kalkylatorn. Avslutar...");
                    keepRunning = false;
                    break;

                default:
                    Console.WriteLine("\nOgiltigt menyval. Välj 1 eller 2.");
                    break;
            }
        }
    }
// Läser in temperatur, enhet och vindhastighet, beräknar WCT och skriver ut resultatet
    static void CalculateWindChill()
    {
        double temperatureC = ReadDouble("Ange utetemperatur i grader Celsius (t.ex. -10 eller -10,5): ");

        string unit;
        while (true)
        {
            Console.Write("Ange enhet för vindhastighet (km/h eller m/s): ");
            unit = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (unit == "km/h" || unit == "m/s")
            {
                break;
            }

            Console.WriteLine("Ogiltig enhet. Skriv antingen km/h eller m/s.");
        }

        // Räknar om vindhastigheten från m/s till km/h om m/s valts
        double windInput = ReadDouble($"Ange vindhastighet i {unit}: ");
        double windSpeedKmh = unit == "m/s" ? windInput * 3.6 : windInput;
// Beräknar Wind Chill Temperature enligt formeln
        double windFactor = Math.Pow(windSpeedKmh, 0.16);
        double wct = 13.12 + (0.6215 * temperatureC) - (11.37 * windFactor) + (0.3965 * temperatureC * windFactor);

        Console.WriteLine();
        Console.WriteLine($"Wind chill-faktorn är {wct.ToString("F1")} grader.");
        Console.WriteLine($"Klassificering: {ClassifyWct(wct)}");
    }
// Läser in ett decimaltal säkert och låter användaren försöka igen vid felaktig inmatning
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? rawInput = Console.ReadLine();

            if (rawInput is null)
            {
                Console.WriteLine("Ogiltig inmatning. Försök igen.");
                continue;
            }

            string normalized = rawInput.Trim().Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                return value;
            }

            Console.WriteLine("Ogiltigt tal. Ange ett numeriskt värde.");
        }
    }

    static string ClassifyWct(double wct)
    {
        if (wct > -25.0)
        {
            return "Kallt";
        }
        else if (wct >= -35.0)
        {
            return "Mycket kallt";
        }
        else if (wct >= -60.0)
        {
            return "Risk för frostskada";
        }
        else
        {
            return "Stor risk för frostskada";
        }
    }
}
