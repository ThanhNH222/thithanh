using System;
using System.Collections.Generic;
using account;
using instruments;

namespace THIC_
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("========== MENU ==========");
                Console.WriteLine("1. Bank Account");
                Console.WriteLine("2. Music Instruments");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunBankAccount();
                        break;
                    case "2":
                        RunInstruments();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option.\n");
                        break;
                }
            }
        }

        static void RunBankAccount()
        {
            Console.WriteLine("Choose Account Type:");
            Console.WriteLine("1. Normal Account");
            Console.WriteLine("2. Exchange Account");
            Console.Write("Enter choice (1/2): ");
            string accType = Console.ReadLine();

            IAccount account = null;

            if (accType == "1")
            {
                Console.Write("Enter initial amount (VND): ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());
                account = new NormalAccount(amount);
            }
            else if (accType == "2")
            {
                Console.Write("Enter foreign amount: ");
                decimal foreignAmount = Convert.ToDecimal(Console.ReadLine());
                Console.Write("Enter exchange rate: ");
                decimal rate = Convert.ToDecimal(Console.ReadLine());
                account = new ExchangeAccount(foreignAmount, rate);
            }
            else
            {
                Console.WriteLine("Invalid account type.\n");
                return;
            }

            Console.WriteLine("\n-- BALANCE CHECK --");
            account.CheckBalance();

            Console.Write("\nEnter amount to transfer (VND): ");
            decimal transferAmount = Convert.ToDecimal(Console.ReadLine());
            account.Transfer(transferAmount);

            Console.WriteLine("\n-- FINAL BALANCE --");
            account.CheckBalance();
            Console.WriteLine();
        }

        static void RunInstruments()
        {
            List<IInstrument> instrumentList = new List<IInstrument>()
            {
                new Guitar("Acoustic Guitar", 2020, 6),
                new Guitar("Electric Guitar", 2018, 7),
                new Piano("Grand Piano", 2015, 88),
                new Piano("Digital Piano", 2021, 76),
                new Guitar("Bass Guitar", 2017, 4)
            };

            Console.WriteLine("-- Music Instruments --\n");
            foreach (var instrument in instrumentList)
            {
                instrument.DisplayInfo();
                instrument.Play();
                Console.WriteLine("-----------------------------\n");
            }
        }
    }
}
