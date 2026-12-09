using System.Text;

namespace Samples.Strings;

static class StringBuilding
{
    static string BuildList(string[] names)
    {
        StringBuilder builder = new();
        builder.AppendLine("Names:");
        for (int i = 0; i < names.Length; i++)
        {
            builder.AppendLine($"{i + 1}. {names[i]}");
        }

        return builder.ToString();
    }

    static void Main()
    {
        string[] names = ["Ada", "Grace", "Linus"];
        string list = BuildList(names);
        Console.Write(list);

        StringBuilder builder = new("C#");
        builder.Insert(0, "Hello, ").Append('!').Replace("C#", ".NET");
        Console.WriteLine(builder.ToString());
    }
}
