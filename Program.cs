using System;

namespace ServiceQueue
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Amount: ");
            int amount = int.Parse(Console.ReadLine().Trim());

            Console.WriteLine("Index: ");
            int index = int.Parse(Console.ReadLine().Trim());

            ServiceQueue queue = new ServiceQueue();
            queue.Enqueue(amount);

            string name = queue.GetPersonName(index);

            Console.WriteLine($"\nName: {queue.GetPersonName(index)}");
        }

    }
}