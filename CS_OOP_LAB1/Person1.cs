namespace CS_OOP_LAB1
{
    public class Person1
    {
        private string fio;
        private int year;

        public Person1()
        {
        }

        public Person1(string fio, int year)
        {
            SetFio(fio);
            SetYear(year);
        }

        public string GetFio()
        {
            return fio;
        }

        public void SetFio(string value)
        {
            fio = value;
        }


        public int GetYear()
        {
            return year;
        }

        public void SetYear(int value)
        {
            year = value;
        }

        public override string ToString()
        {
            return "Person1{" + "fio=" + GetFio() + ", year=" + GetYear() + '}';
        }
    }
}
