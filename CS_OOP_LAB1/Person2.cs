using System;

namespace CS_OOP_LAB1
{
    public class Person2
    {
        private string inn;

        string Fio { get; set; }
        int Year { get; set; }

        private string GetInn()
        {
            return inn;
        }

        public Person2()
        {
        }

        public Person2(string fio, int year, string inn)
        {
            Fio = fio;
            Year = year;
            this.inn = inn;
        }

        public override string ToString()
        {
            return "Person2{" + "fio=" + Fio + ", year=" + Year + ", inn=" + GetInn() + '}';
        }

    }
}
