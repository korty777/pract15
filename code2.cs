using System;
using System.Collections.Generic;


namespace ConsoleApp10
{
    interface  price
    {
        void Price();

    }
    interface guarantee
    {
        void SetGuarantee(int guarantee);

    }
    class Phone : price
    {
        private int guarantee;
        private int price;
        public void Price(int price, int guarantee)
        {
            this.price = price;
            this guarrantee = guarantee;
        }
        public int GetPrice()
        {
            return price;
        }
        public int GetGuarantee()
        {
            return guarantee;
        }
    }
    class Laptop : price
    {
        private int price;
        public Laptop(int price)
        {
            this.price=price;
        }
        public int GetPrice()
        {
            return price;
        }
        class code2
    {
        static void Main()
        {
            List<price> devices = new List<>
        {
            new Phone(50000, 24),
            new Fun(100000, 36)
        };

            foreach (var device in devices)
            {
                device.TurnOn();

                if (device is level level)
                {
                    level.SetLevel(30);
                }

                device.TurnOff();

                Console.WriteLine();
            }
        }
    }
}
