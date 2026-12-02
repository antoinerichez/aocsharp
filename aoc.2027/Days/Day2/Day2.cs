using aoc.common;

namespace aoc._2027.Days.Day2;

public sealed class Day2 : Day<string>
{
    public override string Input { get; init; }

    public Day2()
    {
        var input = File.ReadAllText("Days/Day2/input.txt");
        Input = input;
    }

    protected override string Part1()
    {
        return ComputeDistance(Input).ToString();
    }

    protected override string Part2()
    {
        // Inputs needs to be rearranged so that we maximise the distance.
        // We should ponderate every position so that we can order the program to maximize the distance.
        var input = Input.Trim().ToCharArray().OrderByDescending(c => c switch
        {
            'r' => 6,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
        }).ToArray();
        return ComputeDistance(new string(input)).ToString();
    }

    private long ComputeDistance(string input)
    {
        const string colors = "roygbv";
        long pos = 0, total = 0;

        foreach (var c in input.Trim())
        {
            var target = colors.IndexOf(c);
            if (target < 0) continue;

            total += ((target - pos - 1) % 6 + 6) % 6 + 1;
            pos = target;
        }

        return total;
    }
}
