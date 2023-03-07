using System;

namespace CS_OOP_LAB2
{
    public class Person4 : APerson3,  ICloneable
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

        public object Clone()
        {
            return new Person4(Fio, Year, Inn);
        }
    }
}
