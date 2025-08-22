using System;

namespace account
{
    public interface IAccount
    {
        void CheckBalance();
        void Transfer(decimal amount);
    }

    public abstract class Account : IAccount
    {
        protected decimal balance;

        public Account(decimal initialAmount)
        {
            balance = initialAmount;
        }

        public virtual void CheckBalance()
        {
            Console.WriteLine($"Your balancer: {balance:N0} đ");
        }

        public virtual void Transfer(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Your transferred {amount:N0} đ, Your balancer: {balance:N0} đ");
            }
        }
    }

    public class NormalAccount : Account
    {
        public NormalAccount(decimal initialAmount) : base(initialAmount) { }
    }

    public class ExchangeAccount : Account
    {
        private decimal exchangeRate;

        public ExchangeAccount(decimal amountInForeign, decimal rate)
            : base(amountInForeign * rate)
        {
            exchangeRate = rate;
        }

        public override void CheckBalance()
        {
            Console.WriteLine($"Your balancer: {balance:N0} đ (Exchange Rate: {exchangeRate})");
        }
    }
}
