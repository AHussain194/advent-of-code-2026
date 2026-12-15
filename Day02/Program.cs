// Advent of Code 2026 - Day 2: Fulminating Farmland
// Part 1: the waypoints repeat r o y g b v forever. Starting on red, add up how far
// the robot travels when each instruction sends it to the next waypoint of that colour.

namespace Day02;

public static class Program
{
    // The colours in the order they repeat. A colour's index here is its position in the cycle.
    private const string Colours = "roygbv";

    public static void Main(string[] args)
    {
        // 1. Check against every example from the puzzle text.
        var examples = new (string Program, long Expected)[]
        {
            ("obbvb", 16),
            ("roygbv", 11),
            ("vbgyor", 30),
            ("vvvvvv", 35),
        };

        bool allPassed = true;
        foreach (var (program, expected) in examples)
        {
            long result = Part1(program);
            Console.WriteLine($"Example {program}: {result} (expected {expected})");
            if (result != expected) allPassed = false;
        }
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

        string input = File.ReadAllText(path);
        Console.WriteLine();
        Console.WriteLine($"Part 1: {Part1(input)}");
    }

    public static long Part1(string program)
    {
        int position = 0;     // index in the cycle of the waypoint the robot is on (0 = red)
        long total = 0;       // long in case the program is very long

        foreach (char instruction in program)
        {
            if (char.IsWhiteSpace(instruction)) continue;   // ignore newlines in the input file

            int target = Colours.IndexOf(instruction);
            if (target == -1)
            {
                throw new ArgumentException($"Unexpected character '{instruction}' in program.");
            }

            // How many steps forward to reach that colour. Adding 6 before % keeps it positive.
            int distance = (target - position + 6) % 6;

            // Distance 0 means it's the same colour, so the robot goes round to the next one: 6 away.
            if (distance == 0) distance = 6;

            total += distance;
            position = target;
        }

        return total;
    }
}