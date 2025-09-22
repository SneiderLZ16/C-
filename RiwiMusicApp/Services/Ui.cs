using System;
using System.Globalization;

namespace RiwiMusicApp.Services
{
    public static class Ui
    {
        public static void Title(string text)
        {
            Console.Clear();
            Console.WriteLine("============================");
            Console.WriteLine(text);
            Console.WriteLine("============================");
        }

        public static void Ok(string text)    { Console.WriteLine($"✔ {text}"); Pause(); }
        public static void Warn(string text)  { Console.WriteLine($"! {text}"); }
        public static void Error(string text) { Console.WriteLine($"✖ {text}"); }
        public static void Pause()            { Console.WriteLine("\nPress any key to continue..."); Console.ReadKey(); }

        public static string Read(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Warn("Please enter a value");
            }
        }

        public static string? ReadOptional(string label)
        {
            Console.Write($"{label}: ");
            string? s = Console.ReadLine();
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        public static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? s = Console.ReadLine();
                try
                {
                    if (int.TryParse(s, out int v) && v >= 0) return v;
                    Warn("Enter a valid non-negative integer");
                }
                catch
                {
                    Warn("Invalid number");
                }
            }
        }

        public static int? ReadIntOptional(string label)
        {
            Console.Write($"{label}: ");
            string? s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            return int.TryParse(s, out int v) && v >= 0 ? v : (int?)null;
        }

        public static decimal ReadDecimal(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? s = Console.ReadLine();
                try
                {
                    if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal v) && v >= 0) return v;
                    Warn("Enter a valid non-negative decimal");
                }
                catch
                {
                    Warn("Invalid decimal");
                }
            }
        }

        public static decimal? ReadDecimalOptional(string label)
        {
            Console.Write($"{label}: ");
            string? s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal v) && v >= 0 ? v : (decimal?)null;
        }

        public static DateTime ReadDate(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string? s = Console.ReadLine();
                try
                {
                    if (DateTime.TryParse(s, out DateTime dt)) return dt;
                    Warn("Enter a valid date like 2025-09-30");
                }
                catch
                {
                    Warn("Invalid date");
                }
            }
        }

        public static DateTime? ReadDateOptional(string label)
        {
            Console.Write($"{label}: ");
            string? s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return null;
            return DateTime.TryParse(s, out DateTime dt) ? dt : (DateTime?)null;
        }
    }
}
