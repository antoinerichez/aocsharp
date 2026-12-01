using aoc.common;

namespace aoc._2027.Day1;

public sealed class Day1 : Day<IEnumerable<int>>
{
    public Day1()
    {
        var input = File.ReadAllLinesAsync("Day1/input.txt").GetAwaiter().GetResult();
        Input = input.Select(int.Parse);
    }

    public override IEnumerable<int> Input { get; init; }

    protected override string Part1()
    {
        var firstThrees = GetFrequencies().OrderByDescending(x => x.Value).Take(3).ToList();
        return (firstThrees[0].Key * firstThrees[1].Key * firstThrees[2].Key).ToString();
    }

    protected override string Part2()
    {
        var lastThrees = GetFrequencies().OrderBy(x => x.Value).Take(3).ToList();
        return (lastThrees[0].Key * lastThrees[1].Key * lastThrees[2].Key).ToString();
    }

    private Dictionary<int, int> GetFrequencies()
    {
        var set = new Dictionary<int, int>();

        foreach (var i in Input)
        {
            if (!set.TryAdd(i, 1))
            {
                set[i]++;
            }
        }

        return set;
    }

}
