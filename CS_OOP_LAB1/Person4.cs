using System;

namespace CS_OOP_LAB1
{
    public class Person4 : APerson3
    {
        public Person4()
        {
        }

        public Person4(string fio, int year, string inn) : base(fio, year, inn)
        {
        }

        public override bool Go(string coordinates)
        {
            Console.WriteLine("Go: " + coordinates);
            return true;
        }

        public void Eating(string food, int amount)
        {
            Console.WriteLine("eating:" + food + "amount:" + amount);
        }

    }
}
