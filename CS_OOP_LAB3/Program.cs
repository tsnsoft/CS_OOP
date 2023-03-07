using System;

namespace CS_OOP_LAB3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person5 bob = new Person5("Bob", 2000, "123456789");
            Person5 anna = new Person5("Anna", 2003, "987654321");
            Person5 john = new Person5("John", 2001, "432659871");
            bob.GetBody().SetPressure("90/120");
            anna.GetBody().SetTemperature(36.6f);
            anna.GetBody().SetPressure("60/100");
            anna.GetBody().SetTemperature(36.8f);
            Console.WriteLine(bob);
            Console.WriteLine(anna);
            Console.WriteLine(john);

            john.GetBody().SetTemperature(37.7f);

            bob.GetFriends().Add(anna);
            bob.GetFriends().Add(john);
            bob.GetFriends().Add(new Person5("Neo", 1990, "777"));

            Console.WriteLine();

            Console.WriteLine("Friends Bob:");
            for (int i = 0; i < bob.GetFriends().Count; i++)
            {
                Console.WriteLine(bob.GetFriends()[i]);
            }

            Console.ReadLine();
        }
    }
}
