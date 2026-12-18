// Advent of Code 2026 - Day 4: Perilous Pier
// Part 1: the printer repeats a list of instructions until the barcode is long enough.
// For each barcode, find the shortest list that matches every known colour ('?' can be anything),
// then add up those lengths.
// Part 2: the whole input is really ONE barcode with stray newlines. Join the lines
// and find the shortest instruction list for that single long barcode.

namespace Day04;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check each example barcode from the puzzle text, then the total.
        var examples = new (string Barcode, int Expected)[]
        {
            ("rgbrgbrgbr", 3),
            ("?rv", 2),
            ("o??v???y", 5),
            ("??bg?v??", 4),
            ("??b?????", 1),
            ("???", 1),
        };

        bool allPassed = true;
        foreach (var (barcode, expected) in examples)
        {
            int result = ShortestInstructions(barcode);
            Console.WriteLine($"Example {barcode}: {result} (expected {expected})");
            if (result != expected) allPassed = false;
        }

        long exampleTotal = Part1(examples.Select(e => e.Barcode));
        Console.WriteLine($"Example total: {exampleTotal} (expected 16)");
        if (exampleTotal != 16) allPassed = false;

        // Part 2 example: the lines joined together need 16 instructions.
        string[] part2Example =
        {
            "rro??", "?g", "?g???", "??r?????", "??g?", "??", "yy?v?o", "???v",
            "b?g??", "?y??v?or", "????r?o", "??", "?????", "?r??v?r"
        };
        long part2ExampleResult = Part2(part2Example);
        Console.WriteLine($"Part 2 example: {part2ExampleResult} (expected 16)");
        if (part2ExampleResult != 16) allPassed = false;

        if (!allPassed)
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

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine();
        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
    }

    public static long Part1(IEnumerable<string> barcodes)
    {
        long total = 0;
        foreach (string line in barcodes)
        {
            string barcode = line.Trim();
            if (barcode.Length == 0) continue;   // skip blank lines
            total += ShortestInstructions(barcode);
        }
        return total;
    }

    public static long Part2(IEnumerable<string> lines)
    {
        // Remove the newlines (and any stray spaces) by joining the trimmed lines into one string.
        string barcode = string.Concat(lines.Select(line => line.Trim()));
        return ShortestInstructions(barcode);
    }

    // The shortest instruction list of length p works if, for every position k from 0 to p-1,
    // all the KNOWN colours at positions k, k+p, k+2p, ... are the same colour
    // (because instruction k gets printed at all of those positions).
    // Try p = 1, 2, 3, ... and return the first one that works.
    public static int ShortestInstructions(string barcode)
    {
        for (int length = 1; length <= barcode.Length; length++)
        {
            if (Works(barcode, length)) return length;
        }
        return barcode.Length;   // never reached: using the whole barcode always works
    }

    private static bool Works(string barcode, int length)
    {
        for (int start = 0; start < length; start++)
        {
            char colour = '?';   // the colour this instruction must be, once we find a known one

            // Visit every position this instruction gets printed at.
            for (int i = start; i < barcode.Length; i += length)
            {
                char c = barcode[i];
                if (c == '?') continue;               // unreadable, so any colour is fine here

                if (colour == '?') colour = c;        // first known colour for this instruction
                else if (c != colour) return false;   // two different known colours clash
            }
        }
        return true;
    }
}