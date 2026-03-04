using System;
class Program
{
    static void Main()
    {
        int[,] arr1=new int[3,3];
        int[,] arr2 = new int[3, 3];
        int[,] arr3 = new int[3, 3];
        Console.WriteLine("enter matrix 1:");
        for(int i=0; i<arr1.GetLength(0); i++)
        {
            for(int j=0;j<arr2.GetLength(1);j++)
                arr1[i,j]=int.Parse(Console.ReadLine());
            Console.WriteLine();
        }
        Console.WriteLine("enter matrix 2:");
        for (int i = 0; i < arr2.GetLength(0); i++)
        {
            for (int j = 0; j < arr2.GetLength(1); j++)
                arr2[i, j] = int.Parse(Console.ReadLine());
            Console.WriteLine();
        }
        Console.WriteLine("Matrix 1 is:");
        for (int i = 0; i < arr1.GetLength(0); i++)
        {
            for (int j = 0; j < arr2.GetLength(1); j++)
                Console.Write(arr1[i,j]+" ");
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("Matrix 2 is:");
        for (int i = 0; i < arr2.GetLength(0); i++)
        {
            for (int j = 0; j < arr2.GetLength(1); j++)
                Console.Write(arr2[i, j] + " ");
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine("addition is:");
        for (int i = 0; i < arr3.GetLength(0); i++)
        {
            for (int j = 0; j < arr3.GetLength(1); j++)
            {
                arr3[i, j] = arr1[i, j] + arr2[i, j] ;
                Console.Write(arr3[i,j]+" ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();


    }
}
