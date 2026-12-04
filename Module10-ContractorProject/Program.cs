using System;
using System.Collections.Generic;
using System.Globalization;

namespace ContractorProject
{
    /// Demo program: lets the user create as many Subcontractor objects as needed
    /// and then displays each one along with its computed pay.
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Subcontractor> subcontractors = new List<Subcontractor>();
            List<double> hoursList = new List<double>();

            Console.WriteLine("=== Subcontractor Pay Calculator ===");

            bool addAnother = true;
            while (addAnother)
            {
                Console.WriteLine("\n--- New Subcontractor ---");

                Subcontractor sub = ReadSubcontractor();
                double hours = ReadDouble("Hours worked: ", 0);

                subcontractors.Add(sub);
                hoursList.Add(hours);

                addAnother = AskYesNo("\nAdd another subcontractor? (y/n): ");
            }

            DisplayReport(subcontractors, hoursList);
        }

        // Prompts for every field and keeps asking until the setters accept the values.
        private static Subcontractor ReadSubcontractor()
        {
            Subcontractor sub = new Subcontractor();

            // Name
            while (true)
            {
                try
                {
                    Console.Write("Contractor name: ");
                    sub.Name = Console.ReadLine();
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  Invalid: {ex.Message}");
                }
            }

            // Number
            while (true)
            {
                try
                {
                    Console.Write("Contractor number: ");
                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("  Invalid: please enter a whole number.");
                        continue;
                    }
                    sub.Number = number;
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  Invalid: {ex.Message}");
                }
            }

            // Start date
            while (true)
            {
                Console.Write("Start date (MM/dd/yyyy): ");
                if (DateTime.TryParse(Console.ReadLine(), CultureInfo.CurrentCulture,
                                      DateTimeStyles.None, out DateTime start))
                {
                    sub.StartDate = start;
                    break;
                }
                Console.WriteLine("  Invalid: please enter a valid date, e.g. 03/15/2024.");
            }

            // Shift
            while (true)
            {
                try
                {
                    Console.Write("Shift (1 = Day, 2 = Night): ");
                    if (!int.TryParse(Console.ReadLine(), out int shift))
                    {
                        Console.WriteLine("  Invalid: please enter 1 or 2.");
                        continue;
                    }
                    sub.Shift = shift;
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  Invalid: {ex.Message}");
                }
            }

            // Hourly pay rate
            while (true)
            {
                try
                {
                    sub.HourlyPayRate = ReadDouble("Hourly pay rate: $", 0);
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  Invalid: {ex.Message}");
                }
            }

            return sub;
        }

        // Reads a double that is at least minValue.
        private static double ReadDouble(string prompt, double minValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), NumberStyles.Float,
                                    CultureInfo.CurrentCulture, out double value) && value >= minValue)
                {
                    return value;
                }
                Console.WriteLine($"  Invalid: please enter a number that is {minValue} or greater.");
            }
        }

        private static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                if (answer == "y" || answer == "yes") return true;
                if (answer == "n" || answer == "no") return false;
                Console.WriteLine("  Please enter y or n.");
            }
        }

        private static void DisplayReport(List<Subcontractor> subs, List<double> hours)
        {
            Console.WriteLine("\n=================== PAY REPORT ===================");

            float total = 0f;
            for (int i = 0; i < subs.Count; i++)
            {
                float pay = subs[i].ComputePay(hours[i]);
                total += pay;

                Console.WriteLine($"\nSubcontractor #{i + 1}");
                Console.WriteLine(subs[i]);
                Console.WriteLine($"Hours Worked: {hours[i]}");
                Console.WriteLine($"Gross Pay: {pay:C}");
                if (subs[i].Shift == 2)
                {
                    Console.WriteLine("(Includes 3% night shift differential)");
                }
            }

            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine($"Subcontractors: {subs.Count}");
            Console.WriteLine($"Total Payroll:  {total:C}");
            Console.WriteLine("==================================================");
        }
    }
}
