//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace HighPerformanceConsoleApp
//{
//    class Program
//    {
//        static async Task Main(string[] args)
//        {
//            Console.WriteLine("Starting High-Performance Data Type Tests...\n");

//            // Primitive Types Test
//            TestPrimitiveTypes();

//            // Collections Test
//            TestCollections();

//            //Interview
//            InterviewTesting();

//            //Interview2
//            TestingParameter("AbCdEf");

//            // Struct and Value Type Test
//            TestStruct();

//            // Async and Task Test
//            await TestAsyncOperations();

//            // Linq and Any Test
//            TestLinqMethods();

//            // Span and Memory Test
//            TestSpanMemory();

//            Console.WriteLine("\nAll tests completed successfully!");
//        }

//        static void TestPrimitiveTypes()
//        {
//            Console.WriteLine("--- Primitive Types Test ---");

//            int number = 100;
//            double pi = 3.14159;
//            char initial = 'A';
//            string message = "Hello, .NET Core 9!";
//            bool isActive = true;

//            Console.WriteLine($"Int: {number}");
//            Console.WriteLine($"Double: {pi}");
//            Console.WriteLine($"Char: {initial}");
//            Console.WriteLine($"String: {message}");
//            Console.WriteLine($"Bool: {isActive}");
//        }

//        static void InterviewTesting()
//        {
//            int[] array = { 2, 66, 44, 22, 48 };

//            int sumOfTwoMax = array.OrderByDescending(x=>x).Take(2).Sum();

//            Console.WriteLine($"The sum of the two maximum values is: {sumOfTwoMax}");
//        }

//        static void TestingParameter(string input)
//        {
//            if (string.IsNullOrEmpty(input))
//            {
//                Console.WriteLine("Input string is null or empty.");
//                return;
//            }

//            List<int> capitalLetterIndices = new List<int>();

//            // Iterate through the string and find indices of capital letters
//            for (int i = 0; i < input.Length; i++)
//            {
//                if (char.IsUpper(input[i]))
//                {
//                    capitalLetterIndices.Add(i);
//                }
//            }

//            // Display the results
//            if (capitalLetterIndices.Count > 0)
//            {
//                Console.WriteLine($"Input String: {input}");
//                Console.WriteLine("Capital Letters Found at Indices:");
//                Console.WriteLine(string.Join(", ", capitalLetterIndices));
//            }
//            else
//            {
//                Console.WriteLine("No capital letters found in the input string.");
//            }
//        }


//        static void TestCollections()
//        {
//            Console.WriteLine("\n--- Collections Test ---");

//            // List
//            var numbers = new List<int> { 1, 2, 3, 4, 5 };
//            Console.WriteLine("List: " + string.Join(", ", numbers));

//            // Dictionary
//            var keyValuePairs = new Dictionary<string, int>
//            {
//                { "One", 1 },
//                { "Two", 2 },
//                { "Three", 3 }
//            };
//            Console.WriteLine("Dictionary:");
//            foreach (var kvp in keyValuePairs)
//            {
//                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
//            }

//            // HashSet
//            var hashSet = new HashSet<string> { "Apple", "Banana", "Cherry" };
//            Console.WriteLine("HashSet: " + string.Join(", ", hashSet));

//            // Queue
//            var queue = new Queue<double>(new[] { 1.1, 2.2, 3.3 });
//            Console.WriteLine("Queue: " + string.Join(", ", queue));
//        }

//        static void TestStruct()
//        {
//            Console.WriteLine("\n--- Struct Test ---");
//            var point = new Point(5, 10);
//            Console.WriteLine($"Point Struct: X={point.X}, Y={point.Y}");
//        }

//        static async Task TestAsyncOperations()
//        {
//            Console.WriteLine("\n--- Async Operations Test ---");
//            Console.WriteLine("Starting async operation...");
//            var result = await PerformAsyncTask();
//            Console.WriteLine($"Async operation completed: {result}");
//        }

//        static void TestLinqMethods()
//        {
//            Console.WriteLine("\n--- LINQ and Any Test ---");
//            var data = new List<string> { "apple", "banana", "cherry" };

//            // LINQ Any Test
//            bool hasApple = data.Any(item => item == "apple");
//            Console.WriteLine($"Contains 'apple': {hasApple}");

//            // LINQ Where Test
//            var filteredData = data.Where(item => item.StartsWith("b")).ToList();
//            Console.WriteLine($"Filtered Data (Starts with 'b'): {string.Join(", ", filteredData)}");
//        }

//        static void TestSpanMemory()
//        {
//            Console.WriteLine("\n--- Span and Memory Test ---");

//            string original = "HighPerformance";
//            ReadOnlySpan<char> span = original.AsSpan(0, 4);
//            Console.WriteLine($"Span Content: {span.ToString()}");

//            int[] numbers = { 1, 2, 3, 4, 5 };
//            Span<int> numberSpan = numbers.AsSpan();
//            numberSpan[0] = 10; // Modify using Span
//            Console.WriteLine($"Modified Array using Span: {string.Join(", ", numbers)}");
//        }

//        static async Task<string> PerformAsyncTask()
//        {
//            await Task.Delay(500); // Simulate a delay
//            return "Task Completed";
//        }

//        struct Point
//        {
//            public int X { get; }
//            public int Y { get; }

//            public Point(int x, int y)
//            {
//                X = x;
//                Y = y;
//            }
//        }
//    }
//}
