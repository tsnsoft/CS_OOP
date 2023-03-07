using System;
using System.Collections.Generic;

namespace CS_OOP_LAB2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person4 bob = new Person4("Bob", 2000, "123456789");
            Person4 anna = new Person4("Anna", 2003, "987654321");
            Person4 john = new Person4("John", 2001, "432659871");

            List<Person4> list = new List<Person4>();
            Dictionary<int, Person4> map = new Dictionary<int, Person4>();
            HashSet<Person4> set = new HashSet<Person4>();

            list.Add(bob); list.Add(anna); list.Add(john);
            map.Add(1, (Person4)(bob).Clone()); map.Add(2, (Person4)(anna).Clone()); map.Add(3, (Person4)(john).Clone());
            set.Add((Person4)(bob).Clone()); set.Add((Person4)(anna).Clone()); set.Add((Person4)(john).Clone());

            // ---------------------------------------------

            Person4 person0 = null;

            Console.Write("number (2..5): ");
            int n = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("* " + (i + 1) + ":");
                Console.Write("fio: "); string fio = Console.ReadLine();
                Console.Write("year: "); int year = Convert.ToInt32(Console.ReadLine());
                Console.Write("inn: "); string inn = Console.ReadLine();
                Person4 person = new Person4(fio, year, inn);
                if (person0 == null) {
                	person0 = person;
                }
                list.Add(person);
                map.Add(i + 10, person);
                set.Add(person);
            }
            Console.WriteLine();

            list.Remove(person0); map.Remove(10); set.Remove(person0);

            list[0].Fio = "*" + list[0].Fio;
            map[1].Fio = "*" + map[1].Fio;

            Console.WriteLine("List:");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }
            Console.WriteLine();

            Console.WriteLine("Map:");
            foreach (KeyValuePair<int, Person4> entry in map)
            {
                Console.WriteLine("key " + entry.Key + ": " + entry.Value);
            }
            Console.WriteLine();

            Console.WriteLine("Set:");
            foreach (Person4 p in set)
            {
                Console.WriteLine(p);
            }
            Console.ReadLine();
        }

    }
}
