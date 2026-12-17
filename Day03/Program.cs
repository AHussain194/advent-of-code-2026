// Advent of Code 2026 - Day 3: Foggy Forest
// Part 1: count every grid-aligned square whose four corners are all trees (#).
// Part 2: count every square at ANY rotation whose four corners are all trees.

namespace Day03;

public static class Program
{
    public static void Main(string[] args)
    {
        // 1. Check both parts against every example map from the puzzle text.
        //    Each map is written as its rows separated by spaces, to keep these lists short.
        var part1Examples = new (string Map, long Expected)[]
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
        var part2Examples = new (string Map, long Expected)[]
        {
            ("#...# ..... ..... ..... #...#", 1),
            (".#... ....# ..... #.... ...#.", 1),
            ("..#.. ..... #...# ..... ..#..", 1),
            ("....#.. ....... #...... ....... ......# ....... ..#....", 1),
            ("#..#..# ....... ....... #..#..# ....... ....... #..#..#", 6),
            ("..#.... ....#.. .#....# ...#... #....#. ..#.... ....#..", 6),
            ("#.### .##.# ##.## .#.#. .##.#", 5),
            ("####### ####### ####### ####### ####### ####### #######", 196),
        };

        bool allPassed = true;
        foreach (var (map, expected) in part1Examples)
        {
            long result = Part1(map.Split(' '));
            Console.WriteLine($"Part 1 example {map}: {result} (expected {expected})");
            if (result != expected) allPassed = false;
        }
        foreach (var (map, expected) in part2Examples)
        {
            long result = Part2(map.Split(' '));
            Console.WriteLine($"Part 2 example {map}: {result} (expected {expected})");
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
        Console.WriteLine($"Part 2: {Part2(grid)}");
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

    public static long Part2(string[] grid)
    {
        // Make a list of where every tree is.
        var trees = new List<(int Row, int Col)>();
        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == '#') trees.Add((row, col));
            }
        }

        long count = 0;

        // Treat every pair of trees (A, B) as one side of a possible square.
        // The side goes from A to B by (dRow, dCol). Turning that by 90 degrees gives
        // (-dCol, dRow), so the other two corners are A + (-dCol, dRow) and B + (-dCol, dRow).
        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                if (a == b) continue;

                int dRow = b.Row - a.Row;
                int dCol = b.Col - a.Col;

                bool corner3 = IsTree(grid, a.Row - dCol, a.Col + dRow);
                bool corner4 = IsTree(grid, b.Row - dCol, b.Col + dRow);

                if (corner3 && corner4)
                {
                    count++;
                }
            }
        }

        // Each square has 4 sides, and going round it in the same turning direction
        // gives exactly 4 ordered pairs (A, B) that find it. So each square was counted 4 times.
        return count / 4;
    }

    // True if (row, col) is inside the map and has a tree on it.
    private static bool IsTree(string[] grid, int row, int col)
    {
        return row >= 0 && row < grid.Length
            && col >= 0 && col < grid[row].Length
            && grid[row][col] == '#';
    }
}