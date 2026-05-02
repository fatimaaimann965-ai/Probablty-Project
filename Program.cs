using System;
using System.Collections.Generic;
using System.Linq;

namespace StatisticalAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Student Name: Batta
            Console.WriteLine("Assignment: Probability and Statistical Distributions");
            Console.WriteLine("---------------------------------------------------");

            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

            Array.Sort(data);

            Console.WriteLine("--- Basic Statistics ---");
            Console.WriteLine($"Mean: {data.Average():F2}");
            Console.WriteLine($"Mode: {FindModeValue(data)}");
            Console.WriteLine($"Median: {CalculateMedianValue(data):F2}");
            Console.WriteLine($"Variance: {ComputeVariance(data):F2}");
            Console.WriteLine($"P20: {FindPercentileValue(data, 20):F2}");
            Console.WriteLine($"P50: {CalculateMedianValue(data):F2}");
            Console.WriteLine($"Q1: {FindPercentileValue(data, 25):F2}");
            Console.WriteLine($"Q2: {CalculateMedianValue(data):F2}");
            Console.WriteLine($"Q3: {FindPercentileValue(data, 75):F2}");
            Console.WriteLine($"Range: {data.Max() - data.Min()}");
            Console.WriteLine($"IQR: {FindPercentileValue(data, 75) - FindPercentileValue(data, 25):F2}");
            Console.WriteLine($"Standard Deviation: {Math.Sqrt(ComputeVariance(data)):F2}");
            Console.WriteLine($"Summation of Divisions: {data.Sum(x => x / data.Length):F2}");

            IdentifyOutliers(data);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double CalculateMedianValue(double[] source)
        {
            int n = source.Length;
            if (n % 2 == 0) return (source[n / 2 - 1] + source[n / 2]) / 2.0;
            return source[n / 2];
        }

        static string FindModeValue(double[] source)
        {
            var groups = source.GroupBy(v => v);
            int maxCount = groups.Max(g => g.Count());
            if (maxCount == 1) return "No mode";
            return string.Join(", ", groups.Where(g => g.Count() == maxCount).Select(g => g.Key));
        }

        static double ComputeVariance(double[] source)
        {
            double mean = source.Average();
            return source.Average(v => Math.Pow(v - mean, 2));
        }

        static double FindPercentileValue(double[] source, double p)
        {
            double index = (p / 100.0) * (source.Length - 1);
            int i = (int)index;
            double fraction = index - i;
            if (i + 1 < source.Length)
                return source[i] + fraction * (source[i + 1] - source[i]);
            return source[i];
        }

        static void IdentifyOutliers(double[] data)
        {
            double q1 = FindPercentileValue(data, 25);
            double q3 = FindPercentileValue(data, 75);
            double iqr = q3 - q1;

            double minLimit = q1 - 1.5 * iqr;
            double maxLimit = q3 + 1.5 * iqr;

            Console.WriteLine("\n--- Outlier Check ---");
            bool found = false;
            foreach (var value in data)
            {
                if (value < minLimit || value > maxLimit)
                {
                    Console.WriteLine($"Outlier detected: {value}");
                    found = true;
                }
            }
            if (!found) Console.WriteLine("No outliers found in the dataset.");
        }
    }
}