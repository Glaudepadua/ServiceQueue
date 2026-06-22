using System;
using System.Collections.Generic;

namespace ServiceQueue
{
    public class ServiceQueue
    {
        private Queue<string> queue = new Queue<string>();
        private List<string> orderedNames = new List<string>();

        public void Enqueue(int amount)
        {
            for (int i = 0; i <= amount; i++)
            {
                string name = "Person " + i;
                queue.Enqueue(name);
                orderedNames.Add(name);

            }
        }

        public string GetPersonName(int index)
        {
            if(index < 0 || index >= orderedNames.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return orderedNames[index];
        }

        public string Dequeue()
        {
            if(queue.Count == 0)
            {
                throw new InvalidOperationException("Empty queue.");
            }

            return queue.Dequeue();
        }
    }
}
