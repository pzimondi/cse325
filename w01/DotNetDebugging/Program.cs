using System.Diagnostics;

// Calculating a Fibonacci number — handy for practicing the debugger
int result = Fibonacci(5);
Console.WriteLine(result);

static int Fibonacci(int n)
{
    Debug.WriteLine($"Entering {nameof(Fibonacci)} method");
    Debug.WriteLine($"Looking for the {n}th Fibonacci number");

    int n1 = 0;
    int n2 = 1;
    int sum;

    // Walking through the sequence one step at a time
    for (int i = 2; i <= n; i++)
    {
        sum = n1 + n2;
        n1 = n2;
        n2 = sum;
        Debug.WriteLineIf(sum == 1, $"sum is 1, n1 is {n1}, n2 is {n2}");
    }

    // Sanity check — the 5th Fibonacci number should be 5
    Debug.Assert(n2 == 5, "The return value is not 5 and it should be.");
    return n == 0 ? n1 : n2;
}