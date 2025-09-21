using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Random rand = new Random();
                int[] arr = new int[10];
                for (int i = 0; i < arr.Length; i++)
                    arr[i] = rand.Next(1, 20); // random values 1-20

                Console.WriteLine("Generated Array: " + string.Join(", ", arr));
                Console.WriteLine("Average: " + CalculateAverage(arr));
                Console.WriteLine("Contains 5? " + ContainsValue(arr, 5));
                Console.WriteLine("Index of 7: " + FindIndex(arr, 7));
                Console.WriteLine("Removed 5: " + string.Join(", ", RemoveElement(arr, 5)));
                var (max, min) = FindMaxMin(arr);
                Console.WriteLine("Max: " + max + ", Min: " + min);
                Console.WriteLine("Reversed: " + string.Join(", ", ReverseArray(arr)));
                Console.WriteLine("Duplicates: " + string.Join(", ", FindDuplicates(arr)));
                Console.WriteLine("Without duplicates: " + string.Join(", ", RemoveDuplicates(arr)));

                // ======= Bubble Sort Section =======
                Console.WriteLine("\nEnter 10 integers:");
                int[] userArr = new int[10];
                for (int i = 0; i < 10; i++)
                    userArr[i] = int.Parse(Console.ReadLine());

                BubbleSort(userArr);
                Console.WriteLine("Sorted Array (Bubble Sort): " + string.Join(", ", userArr));

                // ======= Linear Search Section =======
                Console.WriteLine("\nEnter a sentence:");
                string sentence = Console.ReadLine();
                Console.WriteLine("Enter a word to search:");
                string word = Console.ReadLine();

                string[] words = sentence.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                bool found = LinearSearch(words, word);

                Console.WriteLine(found ? $"The word \"{word}\" was found!" : $"The word \"{word}\" was not found!");
            }
        // 1. Calculate average value of array elements
        static double CalculateAverage(int[] arr)
        {
            int sum = 0;
            foreach (int num in arr)
                sum += num;
            return (double)sum / arr.Length;
        }

        // 2. Test if an array contains a specific value
        static bool ContainsValue(int[] arr, int value)
        {
            foreach (int num in arr)
                if (num == value) return true;
            return false;
        }

        // 3. Find the index of an array element
        static int FindIndex(int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == value) return i;
            return -1; // not found
        }

        // 4. Remove a specific element from an array
        static int[] RemoveElement(int[] arr, int value)
        {
            List<int> newArr = new List<int>();
            foreach (int num in arr)
                if (num != value) newArr.Add(num);
            return newArr.ToArray();
        }

        // 5. Find maximum and minimum value of an array
        static (int max, int min) FindMaxMin(int[] arr)
        {
            int max = arr[0], min = arr[0];
            foreach (int num in arr)
            {
                if (num > max) max = num;
                if (num < min) min = num;
            }
            return (max, min);
        }

        // 6. Reverse an array
        static int[] ReverseArray(int[] arr)
        {
            int[] reversed = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
                reversed[i] = arr[arr.Length - 1 - i];
            return reversed;
        }

        // 7. Find duplicate values in an array
        static List<int> FindDuplicates(int[] arr)
        {
            List<int> duplicates = new List<int>();
            HashSet<int> seen = new HashSet<int>();
            foreach (int num in arr)
            {
                if (seen.Contains(num) && !duplicates.Contains(num))
                    duplicates.Add(num);
                else
                    seen.Add(num);
            }
            return duplicates;
        }

        // 8. Remove duplicate elements from an array
        static int[] RemoveDuplicates(int[] arr)
        {
            HashSet<int> unique = new HashSet<int>(arr);
            int[] result = new int[unique.Count];
            unique.CopyTo(result);
            return result;
        }

        // Bubble Sort
        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // swap
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        // Linear Search in string
        static bool LinearSearch(string[] words, string target)
        {
            foreach (string word in words)
                if (word.Equals(target, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }

}
