using System;
using System.Threading;
class BankAccount
{
    private int balance = 0;
    private readonly object locker = new object();
    private bool isLocked = false;
    public void Deposit(int amount)
    {
        lock (locker)
        {
            if (isLocked) return;

            balance += amount;
            Console.WriteLine($"Пополнение: +{amount}, Баланс: {balance}");
        }
    }
    public void Withdraw(int amount)
    {
        lock (locker)
        {
            if (isLocked) return;
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Снятие: -{amount}, Баланс: {balance}");
            }
            else
            {
                Console.WriteLine($"Недостаточно средств: Баланс {balance}");
            }
        }
    }
    public void LockAccount()
    {
        lock (locker)
        {
            isLocked = true;
            Console.WriteLine("Счет заблокирован");
        }
    }
    public int GetBalance()
    {
        return balance;
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("TASK 1: Race Condition");
        BankAccount account = new BankAccount();

        Thread t1 = new Thread(() =>
        {
            for (int i = 0; i < 10; i++)
            {
                account.Deposit(100);
                Thread.Sleep(50);
            }
        });
        Thread t2 = new Thread(() =>
        {
            for (int i = 0; i < 10; i++)
            {
                account.Withdraw(50);
                Thread.Sleep(50);
            }
        });
        Thread t3 = new Thread(() =>
        {
            Thread.Sleep(300);
            account.LockAccount();
        });
        t1.Start();
        t2.Start();
        t3.Start();
        t1.Join();
        t2.Join();
        t3.Join();
        Console.WriteLine($"Финальный баланс: {account.GetBalance()}");
        Console.WriteLine("\nTASK 2: ThreadPool");
        int ordersCount = 10;
        CountdownEvent countdown = new CountdownEvent(ordersCount);
        for (int i = 1; i <= ordersCount; i++)
        {
            ThreadPool.QueueUserWorkItem(ProcessOrder, new Tuple<int, CountdownEvent>(i, countdown));
        }
        countdown.Wait();

        Console.WriteLine("Все заказы обработаны");
    }
    static void ProcessOrder(object state)
    {
        var data = (Tuple<int, CountdownEvent>)state;
        int orderNumber = data.Item1;
        CountdownEvent countdown = data.Item2;
        Thread.Sleep(500);
        Console.WriteLine($"Заказ {orderNumber} обработано на потоке {Thread.CurrentThread.ManagedThreadId}");
        countdown.Signal();
    }
}