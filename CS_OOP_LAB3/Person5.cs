using System.Collections.Generic;

namespace CS_OOP_LAB3
{
    public class Person5 : Person4
    {
        public Person5()
        {
        }

        public Person5(string fio, int year, string inn) : base(fio, year, inn)
        {
        }

        private List<Person5> friends = new List<Person5>();
        private readonly Body body = new Body();

        public List<Person5> GetFriends()
        {
            return friends;
        }

        public void SetFriends(List<Person5> value)
        {
            friends = value;
        }

        public Body GetBody()
        {
            return body;
        }

        public class Body
        {
            private float temperature;
            private string pressure;

            public float GetTemperature()
            {
                return temperature;
            }

            public void SetTemperature(float temperature)
            {
                this.temperature = temperature;
            }

            public string GetPressure()
            {
                return pressure;
            }

            public void SetPressure(string pressure)
            {
                this.pressure = pressure;
            }

            public override string ToString()
            {
                return "temperature=" + temperature + ", pressure=" + pressure;
            }
        }

        public override string ToString()
        {
            return "Person5{" + base.ToString() + ", " + body + '}';
        }

    }
}
