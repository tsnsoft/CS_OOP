using System;

namespace CS_OOP_LAB1
{
    class Program
    {
        public static void Main(string[] args)
        {
            Person1 john = new Person1();
            john.SetFio("John");
            john.SetYear(2000);
            Console.WriteLine(john);

            var smith = new Person2("Smith", 2000, "1234567");
            Console.WriteLine(smith);

            Person4 bob = new Person4
            {
                Fio = "Bob",
                Year = 2000,
                Inn = "123456789"
            };
            Console.WriteLine(bob);

            Person4 anna = new Person4("Anna", 2003, "987654321");
            Console.WriteLine(anna);

            Console.ReadLine();
        }
    }
}