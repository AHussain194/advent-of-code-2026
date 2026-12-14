// Advent of Code 2026 - Day 1: Dusty Shed
// Part 1: multiply together the three MOST common IDs.
// Part 2: multiply together the three LEAST common IDs.

namespace Day01;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check both parts against the worked example from the puzzle text.
        string[] example =
        {
            "57", "57", "55", "57", "76", "78", "57", "45", "43", "78", "43",
            "76", "43", "78", "57", "45", "57", "76", "43", "43", "76"
        };
        long example1 = Part1(example);
        long example2 = Part2(example);
        Console.WriteLine($"Example part 1: {example1} (expected 186276)");
        Console.WriteLine($"Example part 2: {example2} (expected 193050)");
        if (example1 != 186276 || example2 != 193050)
        {
            Console.WriteLine("Example check FAILED - not running on real input.");
            return;
        }

        // 2. Run on the real puzzle input (input.txt, or a path passed as an argument).
        string path = args.Length > 0 ? args[0] : "input.txt";
        if (!File.Exists(path))
        {
            Console.WriteLine($"Could not find {Path.GetFullPath(path)}");
            Console.WriteLine("Set input.txt to 'Copy if newer' in its Properties.");
            return;
        }

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine();
        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
    }

    public static long Part1(IEnumerable<string> lines)
    {
        // Most common first.
        return MultiplyFirstThree(CountIds(lines), mostCommonFirst: true);
    }

    public static long Part2(IEnumerable<string> lines)
    {
        // Least common first.
        return MultiplyFirstThree(CountIds(lines), mostCommonFirst: false);
    }

    // Count how many times each ID appears.
    private static Dictionary<int, int> CountIds(IEnumerable<string> lines)
    {
        var counts = new Dictionary<int, int>();
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;   // skip blank lines (e.g. trailing newline)
            int id = int.Parse(line.Trim());
            counts[id] = counts.GetValueOrDefault(id) + 1;
        }
        return counts;
    }

    // Sort the IDs by how often they appear, take the first three, and multiply them.
    private static long MultiplyFirstThree(Dictionary<int, int> counts, bool mostCommonFirst)
    {
        var sorted = mostCommonFirst
            ? counts.OrderByDescending(pair => pair.Value).ToList()
            : counts.OrderBy(pair => pair.Value).ToList();

        // If the 3rd and 4th IDs appear the same number of times, "the three" is ambiguous.
        if (sorted.Count > 3 && sorted[2].Value == sorted[3].Value)
        {
            Console.WriteLine($"Warning: tie for 3rd place (IDs {sorted[2].Key} and {sorted[3].Key} " +
                              $"both appear {sorted[2].Value} times).");
        }

        long product = 1;   // long avoids overflow if the IDs are large
        foreach (var pair in sorted.Take(3))
        {
            product *= pair.Key;
        }
        return product;
    }
}