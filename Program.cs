// See https://aka.ms/new-console-template for more information




/*Write a program in C# Sharp to print all unique elements in an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 1
element - 1 : 5
element - 2 : 1
Expected Output :
The unique elements found in the array are :
5*/




using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Input the number of elements to be stored in the array: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        // Read array elements
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Dictionary to store frequency
        Dictionary<int, int> frequency = new Dictionary<int, int>();

        foreach (int num in arr)
        {
            if (frequency.ContainsKey(num))
            {
                frequency[num]++;
            }
            else
            {
                frequency[num] = 1;
            }
        }

        // Print only unique elements (frequency == 1)
        Console.WriteLine("\nThe unique elements found in the array are:");
        foreach (var kvp in frequency)
        {
            if (kvp.Value == 1)
            {
                Console.WriteLine(kvp.Key);
            }
        }
    }
}

