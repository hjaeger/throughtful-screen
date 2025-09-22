using Thoughtful.Screen.PackageSorter;

Console.WriteLine("Package Sorter");
Console.WriteLine("--------------");

while (true)
{
    Console.WriteLine();
    var width = ReadPositiveLong("width (cm)");
    var height = ReadPositiveLong("height (cm)");
    var length = ReadPositiveLong("length (cm)");
    var mass = ReadPositiveLong("mass (kg)");

    var result = Sorter.Sort(width, height, length, mass);
    Console.WriteLine();
    Console.WriteLine($"Sorter result: {result}");

    Console.Write("Do you want to exit? (y/n): ");
    var exitResponse = Console.ReadLine();
    if (ShouldExit(exitResponse))
    {
        break;
    }
}

Console.WriteLine("Goodbye!");

static long ReadPositiveLong(string label)
{
    while (true)
    {
        Console.Write($"Enter {label}: ");
        var input = Console.ReadLine();

        if (long.TryParse(input, out var value) && value > 0)
        {
            return value;
        }

        Console.WriteLine("Please enter a positive whole number.");
    }
}

static bool ShouldExit(string? response)
{
    if (string.IsNullOrWhiteSpace(response))
    {
        return false;
    }

    var trimmed = response.Trim();
    return string.Equals(trimmed, "y", StringComparison.OrdinalIgnoreCase)
           || string.Equals(trimmed, "yes", StringComparison.OrdinalIgnoreCase);
}
