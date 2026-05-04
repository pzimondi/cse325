using Humanizer;

// Showing off what the Humanizer package can do
Console.WriteLine("Quantities:");
ShowQuantities();

Console.WriteLine("\nDate and Time:");
ShowDates();

static void ShowQuantities()
{
    // Humanizer makes pluralization easy
    Console.WriteLine("case".ToQuantity(0));
    Console.WriteLine("case".ToQuantity(1));
    Console.WriteLine("case".ToQuantity(5));
}

static void ShowDates()
{
    // Turning timestamps into human-readable phrases
    Console.WriteLine(DateTime.UtcNow.AddHours(-24).Humanize());
    Console.WriteLine(DateTime.UtcNow.AddHours(-2).Humanize());
    Console.WriteLine(TimeSpan.FromDays(1).Humanize());
    Console.WriteLine(TimeSpan.FromDays(16).Humanize());
}