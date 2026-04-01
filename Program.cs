using System.Globalization;
using System.Text.Json;

class Item
{
    public string title = "";
    public decimal amount = 0.0m;
    public uint month = 0;
}

class MoneyTracker
{
    public List<Item> items = new();

    public decimal CurrentBalance {
        get {
            return items.Sum(x => x.amount);
        }

        /* read-only property */
    }

    private string GetPath(string prompt)
    {
        Console.Write(prompt);
        string inputPath = Console.ReadLine().Trim().Trim(['"', '\'']);
        return inputPath.IndexOf(":") >= 0 ? inputPath : Path.Combine(Environment.CurrentDirectory, inputPath);
    }

    private Item AskItem(Item? editItem = null)
    {
        Item item = new();

        while (true)
        {
            Console.Write(editItem != null ? "Enter title (leave blank to keep original value): " : "Enter title: ");
            item.title = Console.ReadLine().Trim();
            if (item.title != "")
            {
                break;
            }
            else if (editItem != null)
            {
                item.title = editItem.title;
                break;
            }
            else
            {
                Console.WriteLine("Title cannot be empty. Try again.");
            }
        }

        while (true)
        {
            Console.Write(editItem != null ? "Enter amount (leave blank to keep original value): " : "Enter amount: ");
            string amountString = Console.ReadLine().Trim();
            if (amountString != "")
            {
                bool isValidDecimal =
                    decimal.TryParse(amountString, CultureInfo.CurrentCulture, out item.amount) ||
                    decimal.TryParse(amountString, CultureInfo.InvariantCulture, out item.amount);
                if (isValidDecimal)
                    break;
                else
                    Console.WriteLine("Amount must be a numeric value. Try again.");
            }
            else if (editItem != null)
            {
                item.amount = editItem.amount;
                break;
            }
        }

        while (true)
        {
            Console.Write(editItem != null ? "Enter month (1-12) (leave blank to keep original value): " : "Enter month (1-12): ");
            string monthString = Console.ReadLine().Trim();
            if (monthString != "")
            {
                bool isValidInt = uint.TryParse(monthString, out item.month);
                if (isValidInt && item.month >= 1 && item.month <= 12)
                    break;
                else if (!isValidInt)
                    Console.WriteLine("Invalid month. Value must be a non-negative number. Try again.");
                else
                    Console.WriteLine("Invalid month. Value must match 1 <= N <= 12. Try again.");
            }
            else if (editItem != null)
            {
                item.month = editItem.month;
                break;
            }
        }

        return item;
    }

    private int SelectItem()
    {
        Console.WriteLine("Press UP-ARROW or DOWN-ARROW to scroll to the desired item - press ENTER to confirm");

        int selectedIndex = -1;
        int activeIndex = 0;

        while (selectedIndex == -1)
        {
            Console.Write($"\rCurrent item: [{activeIndex}] {items[activeIndex].title.PadRight(96)}");

            var key = Console.ReadKey(false).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    if (activeIndex > 0)
                        activeIndex--;
                    break;
                case ConsoleKey.DownArrow:
                    if (activeIndex + 1 < items.Count)
                        activeIndex++;
                    break;
                case ConsoleKey.Enter:
                    selectedIndex = activeIndex;
                    break;
            }
        }

        Console.WriteLine(); // break to new line

        return selectedIndex;
    }

    public void ShowItems()
    {
        if (items.Count < 1)
        {
            Console.WriteLine("No items have been added yet.");
            return;
        }

        Console.WriteLine("Enter desired transaction types to show:");
        Console.WriteLine("  1. All");
        Console.WriteLine("  2. Incomes");
        Console.WriteLine("  3. Expenses");
        Console.Write("Filter: ");
        string transactionTypes = Console.ReadLine().Trim();
        Console.WriteLine(); // blank line separator

        Console.WriteLine("Enter desired value to order by:");
        Console.WriteLine("  1. Title");
        Console.WriteLine("  2. Amount");
        Console.WriteLine("  3. Month");
        Console.Write("Order by: ");
        string orderBy = Console.ReadLine().Trim();
        Console.WriteLine(); // blank line separator

        Console.WriteLine("Enter desired order way:");
        Console.WriteLine("  1. Ascending");
        Console.WriteLine("  2. Descending");
        Console.Write("Order way: ");
        string orderWay = Console.ReadLine().Trim();
        Console.WriteLine(); // blank line separator

        List<Item> filteredItems = items.ToList();

        if (transactionTypes == "2")
            filteredItems = filteredItems.Where(x => x.amount > 0).ToList();
        else if (transactionTypes == "3")
            filteredItems = filteredItems.Where(x => x.amount < 0).ToList();

        if (orderBy == "1")
            filteredItems = orderWay == "1" ? filteredItems.OrderBy(x => x.title).ToList() : filteredItems.OrderByDescending(x => x.title).ToList();
        else if (orderBy == "2")
            filteredItems = orderWay == "1" ? filteredItems.OrderBy(x => x.amount).ToList() : filteredItems.OrderByDescending(x => x.amount).ToList();
        else if (orderBy == "3")
            filteredItems = orderWay == "1" ? filteredItems.OrderBy(x => x.month).ToList() : filteredItems.OrderByDescending(x => x.month).ToList();

        string[] months = [
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December",
        ];

        foreach (Item item in filteredItems)
        {
            if (item.amount < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{item.amount} kr | {months[item.month - 1]} | {item.title}");
                Console.ResetColor();
            }
            else if (item.amount > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{item.amount} kr | {months[item.month - 1]} | {item.title}");
                Console.ResetColor();
            }
        }

        Console.WriteLine();
        Console.Write("Press enter to continue...");
        Console.ReadLine();
    }

    public void AddItem()
    {
        Item item = AskItem();

        items.Add(item);
    }

    public void EditItem()
    {
        if (items.Count < 1)
        {
            Console.WriteLine("No items have been added yet.");
            return;
        }

        int selectedIndex = SelectItem();

        Console.WriteLine($"Editing entry: {items[selectedIndex].title}");

        Item editedEntry = AskItem(items[selectedIndex]);

        items[selectedIndex] = editedEntry;
    }

    public void RemoveItem()
    {
        if (items.Count < 1)
        {
            Console.WriteLine("No items have been added yet.");
            return;
        }

        int selectedIndex = SelectItem();

        items.RemoveAt(selectedIndex);
    }

    public void SaveToFile()
    {
        string path = GetPath("Save work to: ");
        string jsonSerializedString = JsonSerializer.Serialize(items, new JsonSerializerOptions { IncludeFields = true });
        File.WriteAllText(path, jsonSerializedString);
    }

    public void LoadFromFile()
    {
        string path = GetPath("Load work from: ");
        string jsonSerializedString = File.ReadAllText(path);
        items = JsonSerializer.Deserialize<List<Item>>(jsonSerializedString, new JsonSerializerOptions { IncludeFields = true });
    }
}

internal class Program
{
    static public void Main(string[] args)
    {
        MoneyTracker moneyTracker = new();

        for (bool running = true; running; )
        {
            Console.WriteLine("\nWelcome to TrackMoney");
            Console.WriteLine($"You have currently {moneyTracker.CurrentBalance} kr on your account.");
            Console.WriteLine("Options:");
            Console.WriteLine("  1. Show items (All/Expenses/Incomes)");
            Console.WriteLine("  2. Add New Expense/Income");
            Console.WriteLine("  3. Edit Item");
            Console.WriteLine("  4. Remove Item");
            Console.WriteLine("  5. Save to file");
            Console.WriteLine("  6. Load from file");
            Console.WriteLine("  7. Quit");
            Console.Write("Enter option: ");

            string userInput = Console.ReadLine().Trim();

            switch (userInput)
            {
                case "1":
                    moneyTracker.ShowItems();
                    break;
                case "2":
                    moneyTracker.AddItem();
                    break;
                case "3":
                    moneyTracker.EditItem();
                    break;
                case "4":
                    moneyTracker.RemoveItem();
                    break;
                case "5":
                    moneyTracker.SaveToFile();
                    break;
                case "6":
                    moneyTracker.LoadFromFile();
                    break;
                case "7":
                    running = false;
                    break;
            }
        }
    }
}