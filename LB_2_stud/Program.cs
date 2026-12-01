using System;
using System.Text;

namespace Lab2Grades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[][] grades = new int[][]
            {
                new int[] { 1, 82, 91, 68, 5, 86, 73, 100, 88, 80 },
                new int[] { 64, 2, 72, 4, 81, 6, 90, 60, 67, 78, 83, 71 },
                new int[] { 89, 100, 3, 88, 97, 7, 83, 91, 87, 92, 98, 85, 96, 79, 93 }
            };

            int totalSum = 0;
            int totalCount = 0;
            int totalMin = grades[0][0];
            int totalMax = grades[0][0];

            Console.WriteLine("Середній бал у групах студентів");

            for (int i = 0; i < grades.Length; i++)
            {
                int[] group = grades[i];
                int sum = 0;
                int min = group[0];
                int max = group[0];

                for (int j = 0; j < group.Length; j++)
                {
                    int grade = group[j];
                    sum += grade;

                    if (grade < min)
                    {
                        min = grade;
                    }

                    if (grade > max)
                    {
                        max = grade;
                    }
                }

                double average = (double)sum / group.Length;

                Console.WriteLine();

                Console.WriteLine($"Група {i + 1} ({group.Length} студентів)");

                Console.WriteLine($"Середній бал: {average:F2}");

                Console.WriteLine($"Мінімальна оцінка: {min}");

                Console.WriteLine($"Максимальна оцінка: {max}");

                totalSum += sum;
                totalCount += group.Length;

                if (min < totalMin)
                {
                    totalMin = min;
                }

                if (max > totalMax)
                {
                    totalMax = max;
                }
            }

            double totalAverage = (double)totalSum / totalCount;

            Console.WriteLine();
            Console.WriteLine($"Увесь потік ({totalCount} студентів)");
            Console.WriteLine($"Середній бал: {totalAverage:F2}");
            Console.WriteLine($"Мінімальна оцінка: {totalMin}");
            Console.WriteLine($"Максимальна оцінка: {totalMax}");
        }
    }
}
