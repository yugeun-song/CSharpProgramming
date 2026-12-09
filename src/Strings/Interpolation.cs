using System.Globalization;

namespace Samples.Strings;

static class Interpolation
{
    static string Describe(string name, int count)
    {
        return $"{name} has {count} item{(count == 1 ? "" : "s")}.";
    }

    static void Main(string[] args)
    {
        string name = args.Length > 0 ? args[0] : "World";
        decimal price = 1234.5m;
        DateTime date = new(2026, 12, 10);

        string greeting = $"Hello, {name}!";
        string description = Describe(name, 3);
        string row = $"|{"Price",-8}|{price,12:N2}|";
        string invariant = string.Create(CultureInfo.InvariantCulture, $"{price:N2} on {date:d}");
        string json = $$"""{ "name": "{{name}}", "length": {{name.Length}} }""";

        string[] lines = [greeting, description, row, invariant, json];
        Console.WriteLine(string.Join(Environment.NewLine, lines));
    }
}
