using System;

namespace TwoList
{
    class Program
    {
        static List<int> listOfNumbers = new List<int> { -6, -6, 1, 2, -9, 3, -21, 4, 0, -12 };

        static LinkedList<int> numbers = new LinkedList<int>(listOfNumbers);

        static void DublicateNegative()
        {
            LinkedListNode<int> currentNode = numbers.First!;

            while (currentNode != null)
            {
                if (currentNode.Value < 0)
                {
                    numbers.AddAfter(currentNode, currentNode.Value);
                    currentNode = currentNode.Next!;
                }
                currentNode = currentNode.Next!;
            }
        }

        static void Main()
        {
            DublicateNegative();
            foreach (int number in numbers)
                Console.Write(number + " ");
        }
    }
}