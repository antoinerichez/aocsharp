using System.Reflection;
using System.Text.RegularExpressions;

namespace aoc.common;

public sealed partial class DayManager
{
    private static readonly Lazy<DayManager> LazyInstance =
        new(() => new DayManager(Assembly.GetEntryAssembly()
                                 ?? throw new InvalidOperationException("No entry assembly.")));

    public static DayManager Instance => LazyInstance.Value;

    public IReadOnlyDictionary<int, Type> Days { get; }

    private DayManager(Assembly assembly)
    {
        Days = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && typeof(IDay).IsAssignableFrom(t)
                        && t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (Type: t, Match: DayNumberRegex().Match(t.Name)))
            .Where(x => x.Match.Success)
            .ToDictionary(x => int.Parse(x.Match.Groups[1].Value), x => x.Type);
    }

    public void Run(string[] args)
    {
        Environment.CurrentDirectory = AppContext.BaseDirectory;
        var day = ParseDay(args);

        if (day is null)
        {
            foreach (var number in Days.Keys.Order())
                RunDay(number);
            return;
        }

        if (!Days.ContainsKey(day.Value))
        {
            Console.Error.WriteLine($"Day {day} not found. Available: {string.Join(", ", Days.Keys.Order())}");
            Environment.ExitCode = 1;
            return;
        }

        RunDay(day.Value);
    }

    public void RunDay(int number)
    {
        var instance = (IDay)Activator.CreateInstance(Days[number])!;
        Console.WriteLine(instance);
    }

    private static int? ParseDay(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            string? value = null;

            if (arg is "-day" or "--day" or "-d" && i + 1 < args.Length)
                value = args[i + 1];
            else if (arg.StartsWith("--day=") || arg.StartsWith("-day="))
                value = arg[(arg.IndexOf('=') + 1)..];

            if (value is null) continue;
            if (int.TryParse(value, out var day)) return day;
            throw new ArgumentException($"Invalid day value: '{value}'.");
        }

        return null;
    }

    [GeneratedRegex(@"^Day(\d+)$")]
    private static partial Regex DayNumberRegex();
}
