using System;

namespace CS_OOP_LAB3
{
    public abstract class APerson3 : IPerson
    {
        public string Fio { get; set; }
        public int Year { get; set; }
        public string Inn { get; set; }

        public APerson3()
        {
        }

        public APerson3(string fio, int year)
        {
            Fio = fio;
            Year = year;
        }

        public APerson3(string fio, int year, string inn)
        {
            Fio = fio;
            Year = year;
            Inn = inn;
        }

        public void Talk(string text)
        {
            Console.WriteLine(text);
        }

        public void eating(string food)
        {
            Console.WriteLine("eating:" + food);
        }

        public override string ToString()
        {
            return "Person{" + "fio=" + Fio + ", year=" + Year + ", inn=" + Inn + '}';
        }

        public abstract bool Go(string coordinates);
    }
}
