using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace bank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================");
            Console.WriteLine(".....XX BANK.....");
            Console.WriteLine("==================");

            Console.WriteLine("Welcome Our Bank");
            Console.WriteLine("==================");

            string BankName = "XX BANK";
            string AccountHolder = "Kayal";
            int AccountNumber = 123123;
            decimal Balance = 10000m;

            Console.WriteLine($"Account Holder : {AccountHolder}");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Current Balance : {Balance}");

            Console.WriteLine("Enter Your Name : ");
            string usear = Console.ReadLine();

            Console.WriteLine(" Enter Your Amount: ");
            decimal userBalance = Convert.ToDecimal(Console.ReadLine());


            Console.WriteLine($"Account Holder Name : {usear}");
            Console.WriteLine($"Account Holder Name : {userBalance}");


            Console.WriteLine();

            Console.WriteLine($"Account Holder : {AccountHolder} \nAccount Number : {AccountNumber}\nBalance : {Balance}");
            Console.WriteLine($"Balance : {Balance:F2}\n");

            string Clear = Console.ReadLine();
            Console.Clear();

            //while (true)
            //{



            //    Console.WriteLine("================\n     Menu\n================");
            //    Console.WriteLine("1.View Account");
            //    Console.WriteLine("2.Check Balance");
            //    Console.WriteLine("3.Deposit");
            //    Console.WriteLine("4.Withdraw");
            //    Console.WriteLine("5.Exit?");


            //    Console.WriteLine("Choose an option:");
            //    string choice = Console.ReadLine();
            //    if (choice == "1")
            //    {
            //        Console.WriteLine($"Account Holder : {AccountHolder}");
            //        Console.WriteLine($"Account Number : {AccountNumber}");
            //        Console.WriteLine($"Current Balance : {Balance}");
            //    }
            //    else if (choice == "2")
            //    {
            //        Console.WriteLine($"Current Balance : {Balance}");
            //    }
            //    else if (choice == "3")
            //    {
            //        Console.WriteLine("Deposit Amount :");
            //        decimal Deposit = Convert.ToDecimal(Console.ReadLine());
            //        if (Deposit > 0)
            //        {
            //            Balance = Balance + Deposit;
            //            Console.WriteLine("Deposit is Suscessfully!!");
            //            Console.WriteLine($"now your Balance : {Balance}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Deposit Faild!!");
            //        }

            //    }
            //    else if (choice == "4")
            //    {
            //        Console.WriteLine("Withraw Amount :");
            //        decimal Withraw = Convert.ToDecimal(Console.ReadLine());
            //        if (Withraw > 0)
            //        {
            //            Balance = Balance - Withraw;
            //            Console.WriteLine("Withrawv is Done!!");
            //            Console.WriteLine($"Now Your Balance : {Balance}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Withrawv is Faild!!");
            //        }
            //    }
            //    else if (choice == "5")
            //    {
            //        Console.Clear();
            //    }
            //    else
            //    {
            //        Console.WriteLine("Worang Answer!!");
            //    }
            //}


            while (true)
            {
                Console.Clear();


                Console.WriteLine("================\n     Menu\n================");
                Console.WriteLine("1.View Account");
                Console.WriteLine("2.Check Balance");
                Console.WriteLine("3.Deposit");
                Console.WriteLine("4.Withdraw");
                Console.WriteLine("5.Exit?");


                Console.WriteLine("Choose an option:");
                string choice = Console.ReadLine();

 
                {
                    switch (choice)
                    {
                        case "1":



                            Console.WriteLine($"Account Holder : {AccountHolder}");
                            Console.WriteLine($"Account Number : {AccountNumber}");
                            Console.WriteLine($"Current Balance : {Balance}");
                            break;
                        case "2":

                            Console.WriteLine($"Current Balance : {Balance}");

                            break;

                        case "3":

                            Console.WriteLine("Deposit Amount :");
                            decimal Deposit = Convert.ToDecimal(Console.ReadLine());
                            if (Deposit > 0)
                            {

                                Balance = Balance + Deposit;
                                Console.WriteLine("Deposit is Suscessfully!!");
                                Console.WriteLine($"now your Balance : {Balance}");
                            }

                            else
                            {
                                Console.WriteLine("Deposit Faild!!");

                            }
                            break;

                        case "4":

                            Console.WriteLine("Withraw Amount :");
                            decimal Withraw = Convert.ToDecimal(Console.ReadLine());
                            if (Withraw > 0 && Withraw <= Balance)
                            {
                                Balance = Balance - Withraw;
                                Console.WriteLine("Withrawv is Done!!");
                                Console.WriteLine($"Now Your Balance : {Balance}");
                            }
                            else
                            {
                                Console.WriteLine("Withrawv is Faild!!");
                            }
                            break;

                        case "5":

                            Console.Clear();
                            break;

                        default:

                            Console.WriteLine("Worang Answer!!");
                            break;
                    }

                    Console.WriteLine("\nPress any key to return to menu...");
                    Console.ReadKey();






                }



            }



        }
    }
}