// My first C# program — printing some output to the console
Console.WriteLine("Hello World!");
Console.WriteLine($"The current time is {DateTime.Now}");

// Figuring out how many days until Christmas
DateTime christmas = new DateTime(DateTime.Now.Year, 12, 25);

// If Christmas already passed this year, look at next year's
if (christmas < DateTime.Now)
{
    christmas = christmas.AddYears(1);
}

int daysLeft = (christmas - DateTime.Now).Days;
Console.WriteLine($"Only {daysLeft} days left until Christmas!");