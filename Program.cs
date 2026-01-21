using System;
using System.Globalization;

namespace FoodBankInventory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Food Bank Inventory System ===");
                Console.WriteLine("1) Add Food Item");
                Console.WriteLine("2) Delete Food Item");
                Console.WriteLine("3) Print Current Food Items");
                Console.WriteLine("4) Exit");
                Console.Write("Choose an option (1-4): ");

                int choice = ReadIntInRange(1, 4);

                switch (choice)
                {
                    case 1:
                        AddFoodItemFlow(inventory);
                        break;

                    case 2:
                        DeleteFoodItemFlow(inventory);
                        break;

                    case 3:
                        PrintInventory(inventory);
                        break;

                    case 4:
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                }
            }
        }

        static void AddFoodItemFlow(Inventory inventory)
        {
            Console.Write("\nEnter item name: ");
            string name = ReadNonEmptyString();

            Console.Write("Enter category: ");
            string category = ReadNonEmptyString();

            Console.Write("Enter quantity (must be 0 or more): ");
            int quantity = ReadIntMin(0);

            Console.Write("Enter expiration date (YYYY-MM-DD): ");
            DateTime expDate = ReadDate("yyyy-MM-dd");

            // Constructor sets info (required)
            FoodItem item = new FoodItem(name, category, quantity, expDate);
            inventory.Add(item);

            Console.WriteLine("Item added.");
        }

        static void DeleteFoodItemFlow(Inventory inventory)
        {
            if (inventory.IsEmpty())
            {
                Console.WriteLine("\nInventory is empty. Nothing to delete.");
                return;
            }

            Console.WriteLine("\nCurrent items:");
            var items = inventory.GetAll();
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {items[i]}");
            }

            Console.Write("Enter the number of the item to delete: ");
            int userNumber = ReadIntInRange(1, items.Count);
            int indexToDelete = userNumber - 1;

            bool success = inventory.DeleteByIndex(indexToDelete);
            Console.WriteLine(success ? "Item deleted." : "Delete failed.");
        }

        static void PrintInventory(Inventory inventory)
        {
            Console.WriteLine("\n=== Current Food Items ===");

            var items = inventory.GetAll();
            if (items.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {items[i]}");
            }
        }

        // -------- Input helpers (basic error handling) --------

        static int ReadIntInRange(int min, int max)
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.Write($"Invalid input. Enter a number from {min} to {max}: ");
            }
        }

        static int ReadIntMin(int min)
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min)
                {
                    return value;
                }
                Console.Write($"Invalid input. Enter a number >= {min}: ");
            }
        }

        static string ReadNonEmptyString()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.Write("Input cannot be blank. Try again: ");
            }
        }

        static DateTime ReadDate(string format)
        {
            while (true)
            {
                string? input = Console.ReadLine();

                if (DateTime.TryParseExact(
                        input,
                        format,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    return date.Date;
                }

                Console.Write($"Invalid date. Use {format} (example: 2026-02-15): ");
            }
        }
    }
}
