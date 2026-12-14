// Advent of Code 2026 - Day 1: Dusty Shed
// Find the three most common IDs in the list and multiply them together.

namespace Day01;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check the solution against the worked example from the puzzle text.
        string[] example =
        {
            "57", "57", "55", "57", "76", "78", "57", "45", "43", "78", "43",
            "76", "43", "78", "57", "45", "57", "76", "43", "43", "76"
        };
        long exampleAnswer = Part1(example);
        Console.WriteLine($"Example: {exampleAnswer} (expected 186276)");
        if (exampleAnswer != 186276)
        {
            Console.WriteLine("Example check FAILED - not running on real input.");
            return;
        }

        // 2. Run on the real puzzle input (input.txt, or a path passed as an argument).
        string path = args.Length > 0 ? args[0] : "input.txt";
        if (!File.Exists(path))
        {
            Console.WriteLine($"Could not find {Path.GetFullPath(path)}");
            Console.WriteLine("Save your puzzle input as input.txt in the Day01 project folder.");
            return;
        }

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine($"Part 1: {Part1(lines)}");
    }

    public static long Part1(IEnumerable<string> lines)
    {
        // Count how many times each ID appears.
        var counts = new Dictionary<int, int>();
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;   // skip blank lines (e.g. trailing newline)
            int id = int.Parse(line.Trim());
            counts[id] = counts.GetValueOrDefault(id) + 1;
        }

        // Sort IDs by count, highest first, and take the top three.
        var topThree = counts
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key);

        // Multiply them together. long avoids overflow if the IDs are large.
        long product = 1;
        foreach (int id in topThree)
        {
            product *= id;
        }
        return product;
    }
}