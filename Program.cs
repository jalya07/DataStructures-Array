namespace datastructures_array;
using System;
class Program
{
    static void Main(string[] args)
    {
        //task1

        //        int[] n = { 3, 4, 6, 7 };
        //        int min = n[0];
        //        for(int i=1; i <n.Length; i++)
        //        {
        //            if (n[i] < min)
        //            {
        //                min = n[i];

        //            }
        //        }
        //        Console.WriteLine(min);


        //task2

        //int[] n = { 3, 4, 6, 7 };
        //int sum = 0;
        //for(int i = 0; i< n.Length; i++)
        //{
        //    sum += n[i];
        //}
        //Console.WriteLine(sum);


        //task3
        //string[] n = { "ayla", "aynur", "jale", "aliya" };
        //for (int i = 0; i < n.Length; i++)
        //{
        //    if (n[i].Length > 4)
        //    {
        //        Console.WriteLine(n[i]);
        //    }
        //}

        //task4
        //int[] n = { 1, 9, 12, 4 };
        //for (int i = 0; i < n.Length; i++)
        //{
        //    for (int j = 2; i < n.Length; j++)
        //    {
        //        if (n[i] % j == 0)
        //        {
        //            Console.WriteLine(n[i]);
        //        }
        //    }
        //}


        //task5
        int[] n = { 1, 2, 4, 3, 6, 7, 8, 9, 10 };
        int a = 55;
        int sum = 0;
        for(int i=0; i<n.Length; i++)
        {
            sum += n[i];
        }
        int m = a - sum;
        Console.WriteLine(m);






    }
}
   








    

