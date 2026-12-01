using System;
using System.Collections;
using System.Collections.Generic;

namespace OneList
{
    class Program
    {
        /// <summary>
        /// Удаляет дубликаты из списка
        /// </summary>
        /// <param name="list">список</param>
        /// <returns></returns>
        private static List<int> RemoveDublicates(List<int> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                for (int j = 0; j < i; j++)
                    if (list[i] == list[j])
                    {
                        list.RemoveAt(i);
                        break;
                    }

            return list;
        } 

        /// <summary>
        /// Точка входа в программу
        /// </summary>
        static void Main()
        {
            List<int> list1 = new List<int> { 1, 2, 43, 23, 6, -12, 0, -4, 99, 73 };
            List<int> list2 = new List<int> { 0, 73, 6, 43, 6, -12, -5, 6, 19 };

            List<int> listUnique = new List<int>();

            list1 = RemoveDublicates(list1);
            list2 = RemoveDublicates(list2);

            listUnique.AddRange(list1);
            listUnique.AddRange(list2);

            listUnique = RemoveDublicates(listUnique);

            foreach (int number in listUnique)
                Console.Write(number + " ");
        }
    }
}