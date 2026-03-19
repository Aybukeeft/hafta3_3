using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Queue<int> kuyruk = new Queue<int>();

        
        kuyruk.Enqueue(10);
        kuyruk.Enqueue(20);
        kuyruk.Enqueue(30);
        kuyruk.Enqueue(40);

        int[] dizi = new int[10];

        
        kuyruk.CopyTo(dizi, 3);

        
        Console.WriteLine("Dizinin elemanları:");
        for (int i = 0; i < dizi.Length; i++)
        {
            Console.WriteLine("dizi[" + i + "] = " + dizi[i]);
        }

        Console.WriteLine("\nKuyruktan çıkanlar:");
        while (kuyruk.Count > 0)
        {
            Console.WriteLine("Çıkan: " + kuyruk.Dequeue());
        }
    }
}