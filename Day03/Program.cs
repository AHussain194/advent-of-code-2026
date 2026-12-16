// Advent of Code 2026 - Day 3: Foggy Forest
// Part 1: count every grid-aligned square whose four corners are all trees (#).

namespace Day03;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check against every example map from the puzzle text.
        //    Each map is written as its rows separated by spaces, to keep this list short.
        var examples = new (string Map, long Expected)[]
        {
            ("#...# ..... ..... ..... #...#", 1),
            (".#..# ..... ..... .#..# .....", 1),
            ("..... ..... .##.. .##.. .....", 1),
            ("#.### .##.# ##.## .#.#. .##.#", 1),
            ("#..# .##. .##. #..#", 2),
            ("#...# ..... ..#.# ..... #.#.#", 2),
            ("#...#.. ....... ..#...# ....... #...#.. ....... ..#...#", 2),
            (".##.. .##.# ..... #.##. ..##.", 2),
            ("#.#.# ..... #.#.# ..... #.#.#", 5),
            ("##### ##### ##### ##### #####", 30),
        };

        bool allPassed = true;
        foreach (var (map, expected) in examples)
        {
            string[] rows = map.Split(' ');
            long result = Part1(rows);
            Console.WriteLine($"Example {map}: {result} (expected {expected})");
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

        // Skip blank lines (e.g. a trailing newline at the end of the file).
        string[] grid = File.ReadAllLines(path)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToArray();

        Console.WriteLine();
        Console.WriteLine($"Part 1: {Part1(grid)}");
    }

    public static long Part1(string[] grid)
    {
        int height = grid.Length;
        int width = grid[0].Length;
        long squares = 0;

        // Treat every tree as the TOP-LEFT corner of a possible square.
        // Counting each square only from its top-left corner means no square is counted twice.
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (grid[row][col] != '#') continue;

                // Try every square size that still fits inside the map.
                for (int size = 1; row + size < height && col + size < width; size++)
                {
                    bool topRight = grid[row][col + size] == '#';
                    bool bottomLeft = grid[row + size][col] == '#';
                    bool bottomRight = grid[row + size][col + size] == '#';

                    if (topRight && bottomLeft && bottomRight)
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }
}