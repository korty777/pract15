using System;

namespace RWC
{
    interface IWorker
    {
        void Work();
    }

    interface IСharger
    {
        void Charge();
    }

    class Robot : IWorker, IСharger
    {
        public string Name { get; private set; }
        public int Energy { get; private set; }

        public Robot(string name)
        {
            Name = name;
            Energy = 100;
        }

        public void Work()
        {
            if (Energy >= 20)
            {
                Energy -= 20;
            }
            else
            {
                Energy = 0;
            }

            Console.WriteLine($"{Name} пропылесосил комнату. Энергия: {Energy}%");
        }

        public void Charge()
        {
            Energy += 50;
            if (Energy > 100)
            {
                Energy = 100;
            }

            Console.WriteLine($"{Name} зарядился после уборки. Энергия: {Energy}%");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Robot[] bot = { new Robot("Коннор") };
            foreach (Robot r in bot)
            {
                r.Work();
                r.Work();
                r.Charge();
                r.Work();
            }

            Console.ReadLine();
        }
    }
}