using aoc.common;

namespace aoc._2027.Days.Day3;

public sealed class Day3 : Day<char[][]>
{
    public override char[][] Input { get; init; }

    public Day3()
    {
        var input = File.ReadAllLines("Days/Day3/input.txt");
        Input = input.Select(line => line.ToCharArray()).ToArray();
    }

    protected override string Part1()
    {
        var rows = Input.Length;
        var cols = Input[0].Length;
        var squares = 0;

        for (var size = 1; size < Math.Max(rows, cols); size++)
        {
            for (var row = 0; row + size < rows; row++)
            {
                for (var col = 0; col + size < cols; col++)
                {
                    if (Input[row][col] == '#' &&
                        Input[row][col + size] == '#' &&
                        Input[row + size][col] == '#' &&
                        Input[row + size][col + size] == '#')
                    {
                        squares++;
                    }
                }
            }
        }

        return squares.ToString();
    }

    protected override string Part2()
    {
        var rows = Input.Length;
        var cols = Input[0].Length;
        var squares = 0;

        var trees = new HashSet<(int, int)>();
        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                if (Input[r][c] == '#')
                {
                    trees.Add((r, c));
                }
            }
        }

        foreach (var (r, c) in trees)
        {
            for (var dr = -rows; dr <= rows; dr++)
            {
                for (var dc = -cols; dc <= cols; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    
                    var r2 = r + dr;
                    var c2 = c + dc;
                    
                    if (r2 < 0 || r2 >= rows || c2 < 0 || c2 >= cols) continue;
                    if (!trees.Contains((r2, c2))) continue;
                    
                    var r3 = r - dc;
                    var c3 = c + dr;
                    var r4 = r2 - dc;
                    var c4 = c2 + dr;
                    
                    if (r3 < 0 || r3 >= rows || c3 < 0 || c3 >= cols) continue;
                    if (r4 < 0 || r4 >= rows || c4 < 0 || c4 >= cols) continue;
                    if (!trees.Contains((r3, c3)) || !trees.Contains((r4, c4))) continue;
                    
                    squares++;
                }
            }
        }

        return (squares / 4).ToString();
    }
}
