using System;
using System.Collections.Generic;

namespace ConsoleApp10
{
    interface price
    {
        int GetPrice();
    }

    interface guarantee
    {
        int GetGuarantee();
    }

    class Phone : price, guarantee
    {
        private int priceValue;
        private int guaranteeValue;

        public Phone(int price, int guarantee)
        {
            this.priceValue = price;
            this.guaranteeValue = guarantee;
        }

        public int GetPrice()
        {
            return priceValue;
        }

        public int GetGuarantee()
        {
            return guaranteeValue;
        }
    }

    class Laptop : price
    {
        private int priceValue;

        public Laptop(int price)
        {
            this.priceValue = price;
        }

        public int GetPrice()
        {
            return priceValue;
        }
    }

    class Program
    {
        static void Main()
        {
            List<price> devices = new List<price>
            {
                new Phone(50000, 24),
                new Laptop(100000),
                new Phone(35000, 12)
            };

            int totalPrice = 0;

            foreach (var device in devices)
            {
                totalPrice += device.GetPrice();
                Console.WriteLine($"Цена товара: {device.GetPrice()} руб.");

                if (device is guarantee g)
                {
                    Console.WriteLine($"Срок гарантии: {g.GetGuarantee()} мес.");
                }

                Console.WriteLine();
            }

            Console.WriteLine($"Общая стоимость всех товаров: {totalPrice} руб.");
        }
    }
}