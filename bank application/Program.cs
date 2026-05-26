using System;
internal class Program
{
    public static void Main(string[] args)
    {
        // Part 1
        Console.WriteLine("ARM Bank");
        Console.WriteLine("------------------------");
        Console.WriteLine("Welcome to ARM Bank");
        Console.WriteLine("------------------------");




        // Part 2
        string bankName = "ARM Bank";
        string accountHolderName = "venu";
        int accountNumber = 1234;
        decimal balance = 0;

        Console.WriteLine("Account Holder Name: " + accountHolderName);
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Current Balance: " + balance);




        // Part 3
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Hello, " + name);

        Console.Write("Enter opening balance: ");
        balance = Convert.ToDecimal(Console.ReadLine());





        // Part 4
        Console.Clear();

        Console.WriteLine("--------- Account Details --------");
        Console.WriteLine("Account Holder Name : " + accountHolderName);
        Console.WriteLine("Account Number      : " + accountNumber);
        Console.WriteLine("Current Balance     : $" + balance.ToString("F2"));
        Console.Clear();



        // Part 5
        Console.WriteLine("------- Banking Menu -------");
        Console.WriteLine("1. View Account");
        Console.WriteLine("2. Check Balance");
        Console.WriteLine("3. Deposit");
        Console.WriteLine("4. Withdraw");
        Console.WriteLine("5. Exit");

        Console.Write("Choose a menu: ");
        int choice = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Selected option: " + choice);




        // Part 6

        if (choice == 1)
        {
            Console.WriteLine("------ Account Details ------");
            Console.WriteLine("Name: " + accountHolderName);
            Console.WriteLine("Account Number: " + accountNumber);
        }


        else if (choice == 2)
        {
            Console.WriteLine("Current Balance: Rs. " + balance);
        }

        else if (choice == 3)
        {
            Console.Write("Enter deposit amount: ");
            decimal Amount = Convert.ToDecimal(Console.ReadLine());

            balance += Amount;

            Console.WriteLine("Deposit Successful");
            Console.WriteLine("New Balance: Rs. " + balance);
        }

        else if (choice == 4)
        {
            Console.Write("Enter withdrawal amount: ");
            decimal Amount = Convert.ToDecimal(Console.ReadLine());

            if (Amount <= balance)
            {
                balance -= Amount;

                Console.WriteLine("Withdrawal Successful");
                Console.WriteLine("Remaining Balance: Rs. " + balance);
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }

        else if (choice == 5)
        {
            Console.WriteLine("Thank You for using ARM Bank");
        }

        else
        {
            Console.WriteLine("Invalid Choice");
        }



        switch (choice)
        {
            case 1:
                Console.WriteLine("Account Holder Name: " + accountHolderName);
                Console.WriteLine("Account Number: " + accountNumber);
                Console.WriteLine("Balance: $" + balance.ToString("F2"));
                break;


            case 2:
                Console.WriteLine("Balance: $" + balance.ToString("F2"));
                break;
        }





        //part-7
        switch (choice)
        {
            case 3:
                Console.Write("Enter deposit amount: ");
                decimal deposit = Convert.ToDecimal(Console.ReadLine());


                if (deposit > 0)
                {
                    balance += deposit;

                    Console.WriteLine("Deposit successful!");
                    Console.WriteLine("New Balance: $" + balance.ToString("F2"));
                }
                else
                {
                    Console.WriteLine("Invalid deposit amount!");
                }
                break;

            default:
                Console.WriteLine("Invalid choice! Please select a valid option.");
                break;

        }




        //part-8
        switch (choice)
        {
            case 4:
                Console.Write("Enter withdraw amount: ");
                decimal withdraw = Convert.ToDecimal(Console.ReadLine());

                if (withdraw > 0)
                {
                    if (withdraw <= balance)
                    {
                        balance -= withdraw;

                        Console.WriteLine("Withdraw successful!");
                        Console.WriteLine("Remaining Balance: $" + balance.ToString("F2"));
                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid withdrawal amount!");
                }
                break;

            case 5:
                Console.WriteLine("Exit...");
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;

        }
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();






        //part-9
        while (choice != 5)
        {
            Console.Clear();

            Console.WriteLine("------- Banking Menu -------");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");

            Console.Write("Choose a menu: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("--- Account Details ---");
                    Console.WriteLine("Account Holder Name: " + accountHolderName);
                    Console.WriteLine("Account Number: " + accountNumber);
                    Console.WriteLine("Balance: $" + balance.ToString("F2"));
                    break;

                case 2:
                    Console.WriteLine("Balance: $" + balance.ToString("F2"));
                    break;

                case 3:
                    Console.Write("Enter deposit amount: ");
                    decimal deposit = Convert.ToDecimal(Console.ReadLine());

                    if (deposit > 0)
                    {
                        balance += deposit;
                        Console.WriteLine("Deposit successful!");
                        Console.WriteLine("New Balance: $" + balance.ToString("F2"));
                    }
                    else
                    {
                        Console.WriteLine("Invalid deposit amount!");
                    }
                    break;

                case 4:
                    Console.Write("Enter withdraw amount: ");
                    decimal withdraw = Convert.ToDecimal(Console.ReadLine());

                    if (withdraw > 0)
                    {
                        if (withdraw <= balance)
                        {
                            balance -= withdraw;
                            Console.WriteLine("Withdraw successful!");
                            Console.WriteLine("Remaining Balance: $" + balance.ToString("F2"));
                        }
                        else
                        {
                            Console.WriteLine("Insufficient balance!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid withdrawal amount!");
                    }
                    break;

                case 5:
                    Console.WriteLine("Thank you for using ARM Bank!");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            if (choice != 5)
            {
                Console.WriteLine("Press any key to return to menu...");
                Console.ReadKey();


            }

        }







        //part-10
        static void ShowWelcome()
        {
            Console.WriteLine("Welcome to ARM Bank");
        }

        static void ShowMenu()
        {
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
        }

        static void ShowAccountDetails()
        {
            Console.WriteLine("Account Details");
        }

        static void Deposit()
        {
            Console.WriteLine("Deposit Money");
        }

        static void Withdraw()
        {
            Console.WriteLine("Withdraw Money");
        }
    }
}        
    