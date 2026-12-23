using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Паттерн: Binary Search. Находим первую позицию, куда можно вставить target.
    static void Task1()
    {
        int[] nums = { 1, 3, 3, 5, 7 };
        int target = 3;

        int left = 0;
        int right = nums.Length;

        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] < target)
                left = mid + 1;
            else
                right = mid;
        }

        Console.WriteLine($"Задача 1: {left}");
    }

    // Паттерн: Prefix Sum. Используем префиксные суммы для быстрых запросов.
    static void Task2()
    {
        int[] nums = { 1, 2, 3, 4, 5 };
        int[,] queries =
        {
            { 0, 2 },
            { 1, 3 },
            { 2, 4 }
        };

        long[] prefix = new long[nums.Length + 1];

        for (int i = 0; i < nums.Length; i++)
            prefix[i + 1] = prefix[i] + nums[i];

        Console.WriteLine("Задача 2:");

        for (int i = 0; i < queries.GetLength(0); i++)
        {
            int left = queries[i, 0];
            int right = queries[i, 1];

            Console.WriteLine(prefix[right + 1] - prefix[left]);
        }
    }

    // Паттерн: Sorting + Merge Intervals. Сортируем и объединяем пересекающиеся интервалы.
    static void Task3()
    {
        int[,] intervals =
        {
            { 1, 3 },
            { 2, 6 },
            { 8, 10 },
            { 10, 12 }
        };

        int n = intervals.GetLength(0);

        Array.Sort(
            GetSortedIntervals(intervals, n),
            (a, b) => a[0].CompareTo(b[0])
        );

        int[][] sorted = GetSortedIntervals(intervals, n);

        List<int[]> result = new List<int[]>();

        for (int i = 0; i < n; i++)
        {
            int start = sorted[i][0];
            int end = sorted[i][1];

            if (result.Count == 0 || start > result[result.Count - 1][1])
            {
                result.Add(new int[] { start, end });
            }
            else
            {
                int last = result.Count - 1;

                if (end > result[last][1])
                    result[last][1] = end;
            }
        }

        Console.WriteLine("Задача 3:");

        foreach (int[] interval in result)
            Console.WriteLine($"[{interval[0]}, {interval[1]}]");
    }

    static int[][] GetSortedIntervals(int[,] intervals, int n)
    {
        int[][] sorted = new int[n][];

        for (int i = 0; i < n; i++)
            sorted[i] = new int[] { intervals[i, 0], intervals[i, 1] };

        Array.Sort(sorted, (a, b) => a[0].CompareTo(b[0]));

        return sorted;
    }

    // Паттерн: Binary Search on Answer. Ищем минимальную вместимость корабля.
    static void Task4()
    {
        int[] weights = { 1, 2, 3, 1, 1 };
        int days = 4;

        long left = 0;
        long right = 0;

        foreach (int weight in weights)
        {
            if (weight > left)
                left = weight;

            right += weight;
        }

        while (left < right)
        {
            long capacity = left + (right - left) / 2;

            int usedDays = 1;
            long currentWeight = 0;

            foreach (int weight in weights)
            {
                if (currentWeight + weight > capacity)
                {
                    usedDays++;
                    currentWeight = 0;
                }

                currentWeight += weight;
            }

            if (usedDays <= days)
                right = capacity;
            else
                left = capacity + 1;
        }

        Console.WriteLine($"Задача 4: {left}");
    }

    // Паттерн: Prefix Sum + Hash Map. Считаем подмассивы с суммой k.
    static void Task5()
    {
        int[] nums = { 1, 1, 1 };
        long k = 2;

        Dictionary<long, long> counts = new Dictionary<long, long>();
        counts[0] = 1;

        long prefix = 0;
        long result = 0;

        foreach (int num in nums)
        {
            prefix += num;

            if (counts.ContainsKey(prefix - k))
                result += counts[prefix - k];

            if (!counts.ContainsKey(prefix))
                counts[prefix] = 0;

            counts[prefix]++;
        }

        Console.WriteLine($"Задача 5: {result}");
    }

    // Паттерн: Sorting + Two Pointers. Определяем максимальное число одновременных встреч.
    static void Task6()
    {
        int[,] meetings =
        {
            { 0, 30 },
            { 5, 10 },
            { 15, 20 }
        };

        int n = meetings.GetLength(0);

        int[] starts = new int[n];
        int[] ends = new int[n];

        for (int i = 0; i < n; i++)
        {
            starts[i] = meetings[i, 0];
            ends[i] = meetings[i, 1];
        }

        Array.Sort(starts);
        Array.Sort(ends);

        int startIndex = 0;
        int endIndex = 0;
        int rooms = 0;
        int maxRooms = 0;

        while (startIndex < n)
        {
            if (starts[startIndex] < ends[endIndex])
            {
                rooms++;

                if (rooms > maxRooms)
                    maxRooms = rooms;

                startIndex++;
            }
            else
            {
                rooms--;
                endIndex++;
            }
        }

        Console.WriteLine($"Задача 6: {maxRooms}");
    }
}
