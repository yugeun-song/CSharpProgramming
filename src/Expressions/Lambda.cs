namespace Samples.Expressions;

static class Lambda
{
    static Func<int, int> CreateMultiplier(int factor)
    {
        return value => value * factor;
    }

    static void Main()
    {
        Func<int, int> square = number => number * number;
        Func<int, int, int> add = (left, right) => left + right;
        Func<int, int> triple = CreateMultiplier(3);
        Action<string> print = Console.WriteLine;

        int[] numbers = [1, 2, 3, 4, 5];
        IEnumerable<int> evenSquares = numbers
            .Where(number => number % 2 == 0)
            .Select(square);
        int sum = numbers.Aggregate(0, add);

        print($"square(4) = {square(4)}");
        print($"triple(4) = {triple(4)}");
        print($"even squares = {string.Join(", ", evenSquares)}");
        print($"sum = {sum}");
    }
}
