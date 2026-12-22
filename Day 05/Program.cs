// Advent of Code 2026 - Day 5: Rhythmic Factory
// Part 1: starting from 0, find every number the fancy microwave can show after at most
// three button presses, and add up the distinct numbers.
// Part 2: the screen only shows up to four digits (a button that would go past 9999 does nothing).
// Find every number reachable with ANY number of presses, and add them up.

using System.Numerics;
using System.Text.RegularExpressions;

namespace Day05;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check against the example from the puzzle text.
        string example = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        BigInteger exampleResult = Part1(example);
        Console.WriteLine($"Example: {exampleResult} (expected 4268)");
        BigInteger example2Result = Part2(example);
        Console.WriteLine($"Example part 2: {example2Result} (expected 35332647)");
        if (exampleResult != 4268 || example2Result != 35332647)
        {
            Console.WriteLine("Example check FAILED - not running on real input.");
            return;
        }

        // 2. Run on the real puzzle input.
        string path = args.Length > 0 ? args[0] : "input.txt";
        if (!File.Exists(path))
        {
            Console.WriteLine($"Could not find {Path.GetFullPath(path)}");
            Console.WriteLine("Set input.txt to 'Copy if newer' in its Properties.");
            return;
        }

        string input = File.ReadAllText(path);
        Console.WriteLine();
        Console.WriteLine($"Part 1: {Part1(input)}");
        Console.WriteLine($"Part 2: {Part2(input)}");
    }

    public static BigInteger Part1(string input, int maxPresses = 3)
    {
        List<string> buttons = ReadButtons(input);

        // 'reached' holds every number seen so far; a HashSet ignores duplicates for us.
        // 'current' holds the numbers reached with exactly the latest number of presses.
        var reached = new HashSet<BigInteger> { 0 };
        var current = new HashSet<BigInteger> { 0 };

        // Breadth-first: press every button from every number, one press at a time.
        for (int press = 0; press < maxPresses; press++)
        {
            var next = new HashSet<BigInteger>();
            foreach (BigInteger value in current)
            {
                foreach (string button in buttons)
                {
                    next.Add(Press(value, button));
                }
            }
            reached.UnionWith(next);
            current = next;
        }

        BigInteger sum = 0;
        foreach (BigInteger value in reached) sum += value;
        return sum;
    }

    public static BigInteger Part2(string input)
    {
        List<string> buttons = ReadButtons(input);
        const int ScreenLimit = 9999;   // four digits at most

        // Breadth-first search with a queue, but now we keep going until nothing new turns up.
        // This always finishes, because only 0..9999 can ever be on the screen.
        var reached = new HashSet<BigInteger> { 0 };
        var queue = new Queue<BigInteger>();
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            BigInteger value = queue.Dequeue();
            foreach (string button in buttons)
            {
                BigInteger next = Press(value, button);

                // Too big for the screen, so the button does nothing: the screen stays at 'value',
                // which we've already got, so there's nothing new to add.
                if (next > ScreenLimit) continue;

                // HashSet.Add returns false if we've seen this number before, so each number
                // is only explored once.
                if (reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        BigInteger sum = 0;
        foreach (BigInteger value in reached) sum += value;
        return sum;
    }

    // Pull out the text inside every pair of square brackets, e.g. "9", "*9", "1->9", "oct".
    private static List<string> ReadButtons(string input)
    {
        return Regex.Matches(input, @"\[(.*?)\]")
            .Select(match => match.Groups[1].Value)
            .ToList();
    }

    // What the screen shows after pressing one button.
    private static BigInteger Press(BigInteger value, string button)
    {
        string digits = value.ToString();

        if (button == "oct")
        {
            return ToOctalDigits(value);
        }
        if (button == "bksp")
        {
            // Drop the last digit; a single digit becomes 0.
            return digits.Length > 1 ? BigInteger.Parse(digits[..^1]) : 0;
        }
        if (button.StartsWith('*'))
        {
            return value * BigInteger.Parse(button[1..]);
        }
        if (button.StartsWith('/'))
        {
            return value / BigInteger.Parse(button[1..]);   // BigInteger division rounds down for positives
        }
        if (button.Contains("->"))
        {
            string[] parts = button.Split("->");
            string replaced = digits.Replace(parts[0], parts[1]);
            return replaced.Length == 0 ? 0 : BigInteger.Parse(replaced);   // Parse also drops leading zeros
        }

        // Otherwise it's a number button: append its digits (or replace a 0).
        return value == 0 ? BigInteger.Parse(button) : BigInteger.Parse(digits + button);
    }

    // The digits of the number written in base 8, read back as an ordinary number.
    // For example 123 in octal is 173, so this returns one hundred and seventy-three.
    private static BigInteger ToOctalDigits(BigInteger value)
    {
        if (value == 0) return 0;

        string octal = "";
        while (value > 0)
        {
            octal = (int)(value % 8) + octal;   // next base-8 digit goes on the front
            value /= 8;
        }
        return BigInteger.Parse(octal);
    }
}