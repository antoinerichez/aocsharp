namespace aoc.common;

public abstract class Day<TInput> : IDay
{
    public abstract TInput Input { get; init; }

    protected virtual string Part1() => "undefined";
    protected virtual string Part2() => "undefined";

    public override string ToString()
    {
        return $"Day {GetType().Name} - Part 1: {Part1()} - Part 2: {Part2()}";
    }
}
