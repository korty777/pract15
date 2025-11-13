using System;

namespace BankTransfer
{
    public interface IDepositWithdraw
    {
        bool Deposit(decimal amount);
        bool Withdraw(decimal amount);
        decimal Balance { get; }
    }
    public interface ITransfer
    {
        bool TransferTo(decimal amount, IDepositWithdraw targetAccount);
    }
    public class BankAccount : IDepositWithdraw, ITransfer
    {
        public decimal Balance { get; private set; }
        public string AccountNumber { get; }

        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма депозита должна быть больше 0. Попытка: {amount}");
                return false;
            }

            Balance += amount;
            Console.WriteLine($"На счёт {AccountNumber} внесено: {amount}. Новый баланс: {Balance}");
            return true;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма снятия должна быть больше 0. Попытка: {amount}");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств на счёте {AccountNumber}. Баланс: {Balance}, попытка снять: {amount}");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Со счёта {AccountNumber} снято: {amount}. Новый баланс: {Balance}");
            return true;
        }
        public bool TransferTo(decimal amount, IDepositWithdraw targetAccount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма перевода должна быть больше 0. Попытка: {amount}");
                return false;
            }
            if (amount > Balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств для перевода со счёта {AccountNumber}. Баланс: {Balance}, попытка перевести: {amount}");
                return false;
            }
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: Целевой счёт не существует.");
                return false;
            }
            if (Withdraw(amount))
            {
                if (targetAccount.Deposit(amount))
                {
                    Console.WriteLine($"Успешный перевод: {amount} со счёта {AccountNumber} на счёт {(targetAccount as BankAccount)?.AccountNumber}");
                    return true;
                }
                else
                {
                    Deposit(amount);
                    Console.WriteLine($"Ошибка: Не удалось завершить перевод. Деньги возвращены на счёт {AccountNumber}");
                    return false;
                }
            }
            return false;
        }
        public void PrintBalance()
        {
            Console.WriteLine($"Счёт {AccountNumber}: Баланс = {Balance}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Банковская система переводов\n");
            BankAccount[] accounts = new BankAccount[2];
            accounts[0] = new BankAccount("ACC001", 1000);
            accounts[1] = new BankAccount("ACC002", 500);
            Console.WriteLine("\nНачальные балансы:");
            foreach (var account in accounts)
            {
                account.PrintBalance();
            }
            Console.WriteLine("\nПеревод 300 с ACC001 на ACC002");
            accounts[0].TransferTo(300, accounts[1]);
            Console.WriteLine("\nБалансы после перевода:");
            foreach (var account in accounts)
            {
                account.PrintBalance();
            }
            Console.WriteLine("\nПопытка перевода 900 с ACC002 на ACC001");
            accounts[1].TransferTo(900, accounts[0]);
            Console.WriteLine("\nПопытка перевода -100 с ACC001 на ACC002");
            accounts[0].TransferTo(-100, accounts[1]);
            Console.WriteLine("\nПопытка перевода на несуществующий счёт");
            accounts[0].TransferTo(100, null);
            Console.WriteLine("\nФинальные балансы:");
            foreach (var account in accounts)
            {
                account.PrintBalance();
            }
            Console.WriteLine("\nРабота программы завершена");
        }
    }
}