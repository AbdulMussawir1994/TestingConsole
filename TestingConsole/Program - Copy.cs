//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace HighPerformanceConsoleApp
//{
//    class Program1
//    {
//        static void Main(string[] args)
//        {
//            Testing();
//        }

//        static void Testing()
//        {
//            int[] array = { 1, 5, 7, 6, 20 };

//            int result = array.OrderByDescending(x => x).Take(2).Sum();

//            Console.WriteLine($"The sum of the two maximum values is: {result}");
//            Console.ReadLine();
//        }

//    }
//}


public class Program
{
    static async Task Main(string[] args)
    {
        await Calculation();
        CheckDates();
        Console.ReadLine();

        var list = new List<int> { 1, 3, 5, 4, 6, 4, 3, 6, 7, 5, 2, 4 };
        var uniqueNumbers = GetUniqueNumbers(list);

        Console.WriteLine(string.Join(", ", uniqueNumbers)); // Output: 1, 7, 2
    }

    public static List<int> GetUniqueNumbers(List<int> numbers)
    {
        return numbers
            .GroupBy(x => x)
            .Where(g => g.Count() == 1)
            .Select(g => g.Key)
            .ToList();
    }

    public static List<int> GetUniqueNumbersFast(List<int> numbers)
    {
        var counts = new Dictionary<int, int>();

        foreach (var num in numbers)
        {
            if (counts.ContainsKey(num))
                counts[num]++;
            else
                counts[num] = 1;
        }

        var unique = new List<int>();
        foreach (var kvp in counts)
        {
            if (kvp.Value == 1)
                unique.Add(kvp.Key);
        }

        return unique;
    }


    static async Task Calculation()
    {
        await Task.Delay(1000);

        string[] result = { "abc", "DCS", "DAS" };

        string highest = result.OrderByDescending(x => x).FirstOrDefault();

        List<int> data = new List<int> { 1, 3, 4, 5, 6, 8 };

        int maxValue = data.OrderByDescending(x => x).FirstOrDefault();

        Console.WriteLine($"Max Value: {maxValue}");


        Console.WriteLine($"Highest Value: {highest}");
    }

    static void CheckDates()
    {
        var UTC = DateTime.UtcNow;
        var Date = DateTime.Now;
        var offset = DateTimeOffset.Now;
        var offsetUtc = DateTimeOffset.UtcNow;

        Console.WriteLine($"DateTime.UtcNow: {UTC}");
        Console.WriteLine($"DateTime.Now: {Date}");
        Console.WriteLine($"DateTimeOffset.Now: {offset}");
        Console.WriteLine($"DateTimeOffset.UtcNow: {offsetUtc}");
    }

    string GoodConcatenant(List<string> data)
    {
        var builder = new System.Text.StringBuilder();
        for (int i = 0; i < data.Count; i++)
        {
            builder.Append(data[i]).Append('\n');
        }
        return builder.ToString();
    }

    void GoodListProcessing(List<int> numbers)
    {
        int count = numbers.Count;
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(numbers[i]);
        }
    }


}
