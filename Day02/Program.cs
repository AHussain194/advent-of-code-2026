// Advent of Code 2026 - Day 2: Fulminating Farmland
// The waypoints repeat r o y g b v forever and the robot starts on red.
// Part 1: add up how far the robot travels following the program as written.
// Part 2: rearrange the program so every move is as long as possible, then add up the distance.

namespace Day02;

public static class Program
{
    // The colours in the order they repeat. A colour's index here is its position in the cycle.
    private const string Colours = "roygbv";

    public static void Main(string[] args)
    {
        // 1. Check both parts against every example from the puzzle text.
        var part1Examples = new (string Program, long Expected)[]
        {
            ("obbvb", 16),
            ("roygbv", 11),
            ("vbgyor", 30),
            ("vvvvvv", 35),
        };
        var part2Examples = new (string Program, long Expected)[]
        {
            ("rybryb", 32),
            ("vrvbvg", 33),
            ("groovyyoyo", 55),
            ("roygbvroygbvroygbv", 103),
        };

        bool allPassed = true;
        foreach (var (program, expected) in part1Examples)
        {
            long result = Part1(program);
            Console.WriteLine($"Part 1 example {program}: {result} (expected {expected})");
            if (result != expected) allPassed = false;
        }
        foreach (var (program, expected) in part2Examples)
        {
            long result = Part2(program);
            Console.WriteLine($"Part 2 example {program}: {result} (expected {expected})");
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
        Console.WriteLine($"Part 2: {Part2(input)}");
    }

    public static long Part1(string program)
    {
        int position = 0;     // index in the cycle of the waypoint the robot is on (0 = red)
        long total = 0;       // long in case the program is very long

        foreach (char instruction in program)
        {
            if (char.IsWhiteSpace(instruction)) continue;   // ignore newlines in the input file

            int target = ColourIndex(instruction);
            int distance = Distance(position, target);
            total += distance;
            position = target;
        }

        return total;
    }

    public static long Part2(string program)
    {
        // Rearranging means order doesn't matter, only how many of each colour we have.
        int[] remaining = new int[Colours.Length];
        int instructionCount = 0;
        foreach (char instruction in program)
        {
            if (char.IsWhiteSpace(instruction)) continue;
            remaining[ColourIndex(instruction)]++;
            instructionCount++;
        }

        int position = 0;     // start on red
        long total = 0;

        // Greedy: for each move, pick the colour that sends the robot furthest.
        // From the current position, the furthest is the same colour (6 away),
        // then the colour just behind it (5 away), and so on down to the next colour (1 away).
        for (int move = 0; move < instructionCount; move++)
        {
            for (int distance = 6; distance >= 1; distance--)
            {
                int target = (position + distance) % 6;
                if (remaining[target] > 0)
                {
                    remaining[target]--;
                    total += distance;
                    position = target;
                    break;   // move made, go on to the next one
                }
            }
        }

        return total;
    }

    // Turn a colour letter into its position in the cycle (r = 0 ... v = 5).
    private static int ColourIndex(char colour)
    {
        int index = Colours.IndexOf(colour);
        if (index == -1)
        {
            throw new ArgumentException($"Unexpected character '{colour}' in program.");
        }
        return index;
    }

    // Steps forward from one colour to the next waypoint of another.
    // Adding 6 before % keeps it positive; 0 means the same colour, which is a full lap of 6.
    private static int Distance(int from, int to)
    {
        int distance = (to - from + 6) % 6;
        return distance == 0 ? 6 : distance;
    }
}