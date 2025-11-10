namespace LinqMethods;

public static class GroupBySamples
{
    public static void Sample1()
    {
        List<int> numbers = [35, 44, 200, 84, 3987, 4, 199, 329, 446, 208];

        var query = numbers.GroupBy(x => x % 2);
        foreach (var group in query)
        {
            Console.WriteLine(group.Key == 0 ? "Even" : "Odd");
            foreach (var i in group)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();
        }
    }
}