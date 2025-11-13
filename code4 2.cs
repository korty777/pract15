using System;

namespace playersAH
{
    interface IAttacker
    {
        void Attack();
    }

    interface IHealer
    {
        void Heal();
    }

    class Druid : IAttacker
    {
        public void Attack()
        {
            Console.WriteLine("Друид стреляет из лука!");
        }
    }

    class Magician : IAttacker, IHealer
    {
        public void Attack()
        {
            Console.WriteLine("Волшебник кастует стену огня!");
        }

        public void Heal()
        {
            Console.WriteLine("Волшебник хилит себя и своего напарника!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IAttacker[] ataka = { new Druid(), new Magician() };
            Console.WriteLine("Атакующие персонажи:");
            foreach (var a in ataka)
            {
                a.Attack();
            }

            IHealer[] lechenie = { new Magician() };
            Console.WriteLine("\nЛечащие персонажи:");
            foreach (var h in lechenie)
            {
                h.Heal();
            }

            Console.ReadLine();
        }
    }
}
