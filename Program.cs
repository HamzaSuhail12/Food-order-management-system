using System;
using System.Collections.Generic;

namespace FoodOrderSystem
{
   
    class Order
    {
        public string CustomerName { get; set; }
        public string FoodItem { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderTime { get; set; }

        public Order(string name, string food, decimal amount)
        {
            CustomerName = name;
            FoodItem = food;
            Amount = amount;
            OrderTime = DateTime.Now;
        }
    }

  
    class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }

        public LogEntry(string message)
        {
            Timestamp = DateTime.Now;
            Message = message;
        }

        public override string ToString()
        {
            return $"[{Timestamp.ToString("yyyy-MM-dd HH:mm:ss")}] {Message}";
        }
    }

    class Program
    {
        
        static Queue<Order> orderQueue = new Queue<Order>();

       
        static List<LogEntry> logs = new List<LogEntry>();

        
        const string MANAGEMENT_PASSWORD = "admin123";
        
        const string LOGS_PASSWORD = "logpass456";
        static int passwordAttempts = 0;

        static void Main(string[] args)
        {
           
            AddLog("User joined the Food Order System");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("      WELCOME TO FOOD ORDER SYSTEM");
                Console.WriteLine("=========================================");
                Console.WriteLine();
                Console.WriteLine("1. Place New Order (For waiters)");
                Console.WriteLine("2. Order Management (For Kitchen Staff)");
                Console.WriteLine("3. For IT personels only (Protected)");
                Console.WriteLine("4. Exit");
                Console.WriteLine();
                Console.Write("Select option (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlaceOrder();
                        break;
                    case "2":
                        ManagementAccess();
                        break;
                    case "3":
                        ViewLogs();
                        break;
                    case "4":
                        AddLog("User exited the Food Order System");
                        Console.WriteLine("Thank you! Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option! Press any key to try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        
        static void AddLog(string message)
        {
            logs.Add(new LogEntry(message));
           
            if (logs.Count > 1000)
            {
                logs.RemoveAt(0);
            }
        }

        
        static void ViewLogs()
        {
            int attempts = 0;

            while (attempts < 3)
            {
                Console.Clear();
                Console.WriteLine("========== VIEW LOGS ==========");
                Console.WriteLine();
                Console.WriteLine($"Attempt {attempts + 1} of 3");
                Console.WriteLine("-----------------------------------------");
                Console.Write("Enter Logs Password: ");
                string password = ReadPassword();

                if (password == LOGS_PASSWORD)
                {
                    attempts = 0; 
                    DisplayLogs();
                    return;
                }
                else
                {
                    attempts++;
                    Console.WriteLine();
                    Console.WriteLine($" Incorrect password! Attempts left: {3 - attempts}");
                    AddLog($"Failed logs access attempt {attempts}/3");

                    if (attempts >= 3)
                    {
                       
                        AddLog("Maximum logs password attempts reached (3/3)");

                        Console.WriteLine();
                        Console.WriteLine("=========================================");
                        Console.WriteLine("       SECURITY ALERT!");
                        Console.WriteLine("=========================================");
                        Console.WriteLine();
                        Console.WriteLine("   Maximum login attempts exceeded.");
                        Console.WriteLine("   For further configuration contact \u001b[1m\u001b[33mabc123@gmail.com\u001b[0m");
                        Console.WriteLine("   This attempt has been logged.");
                        Console.WriteLine();
                        Console.WriteLine("Press any key to return to main menu...");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                    }
                }
            }
        }

      
        static void DisplayLogs()
        {
            Console.Clear();
            Console.WriteLine("========== SYSTEM LOGS ==========");
            Console.WriteLine();

            if (logs.Count == 0)
            {
                Console.WriteLine("No logs available.");
            }
            else
            {
                Console.WriteLine($"Total Log Entries: {logs.Count}");
                Console.WriteLine("=========================================");
                Console.WriteLine();

                
                for (int i = logs.Count - 1; i >= 0; i--)
                {
                    Console.WriteLine(logs[i].ToString());
                }
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();
        }

        
        static void PlaceOrder()
        {
            Console.Clear();
            Console.WriteLine("========== PLACE NEW ORDER ==========");
            Console.WriteLine();

            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Food Item: ");
            string food = Console.ReadLine();

            Console.Write("Enter Amount Received ($): ");
            decimal amount;
            while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
            {
                Console.Write("Invalid amount! Enter a valid amount ($): ");
            }

            
            Order newOrder = new Order(name, food, amount);
            orderQueue.Enqueue(newOrder);

           
            AddLog($"New order placed: {name} ordered {food} (${amount})");

            Console.Clear();
            Console.WriteLine("=========================================");
            Console.WriteLine("       ORDER RECEIVED SUCCESSFULLY!");
            Console.WriteLine("=========================================");
            Console.WriteLine();
            Console.WriteLine($"Customer: {name}");
            Console.WriteLine($"Food Item: {food}");
            Console.WriteLine($"Amount: ${amount}");
            Console.WriteLine($"Time: {DateTime.Now.ToString("hh:mm:ss tt")}");
            Console.WriteLine();
            Console.WriteLine($"Total orders in queue: {orderQueue.Count}");
            Console.WriteLine();
            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();
        }

        
        static void ManagementAccess()
        {
          
            passwordAttempts = 0;

            while (passwordAttempts < 3)
            {
                Console.Clear();
                Console.WriteLine("========== MANAGEMENT ACCESS ==========");
                Console.WriteLine();
                Console.WriteLine($"Attempt {passwordAttempts + 1} of 3");
                Console.WriteLine("-----------------------------------------");
                Console.Write("Enter Management Password: ");
                string password = ReadPassword(); 

                if (password == MANAGEMENT_PASSWORD)
                {
                    passwordAttempts = 0; 
                    AddLog("Management access granted");
                    ShowAllOrders();
                    return; 
                }
                else
                {
                    passwordAttempts++;
                    Console.WriteLine();
                    Console.WriteLine($" Incorrect password! Attempts left: {3 - passwordAttempts}");
                    AddLog($"Failed management access attempt {passwordAttempts}/3");

                    if (passwordAttempts >= 3)
                    {
                       
                        AddLog("Maximum management password attempts reached (3/3)");

                        Console.WriteLine();
                        Console.WriteLine("=========================================");
                        Console.WriteLine("       SECURITY ALERT!");
                        Console.WriteLine("=========================================");
                        Console.WriteLine();
                        Console.WriteLine("   Ask the management to give access.");
                        Console.WriteLine("   For further configuration contact \x1b[1m\x1b[33mabc123@gmail.com\x1b[0m ");
                        
                        Console.WriteLine("   Maximum login attempts exceeded.");
                        Console.WriteLine();
                        Console.WriteLine("Press any key to return to main menu...");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                    }
                }
            }
        }

        
        static void ShowAllOrders()
        {
            Console.Clear();
            Console.WriteLine("========== ALL ORDERS (FIFO) ==========");
            Console.WriteLine();

            if (orderQueue.Count == 0)
            {
                Console.WriteLine("No orders to display.");
            }
            else
            {
                Console.WriteLine($"Total Orders: {orderQueue.Count}");
                Console.WriteLine("-----------------------------------------");

                Console.WriteLine();

                int orderNumber = 1;
                foreach (Order order in orderQueue)
                {
                    Console.WriteLine($"#{orderNumber}. {order.CustomerName} | {order.FoodItem} | ${order.Amount} | {order.OrderTime.ToString("hh:mm:ss tt")}");
                    orderNumber++;
                }
            }

            Console.WriteLine();
            Console.WriteLine("-----------------------------------------");

            
            if (orderQueue.Count > 0)
            {
                Console.WriteLine("Press [S] to serve (remove) the first order");
                Console.WriteLine("Press any other key to return to main menu");
                Console.Write("Your choice: ");

                string choice = Console.ReadKey().KeyChar.ToString().ToUpper();
                Console.WriteLine();

                if (choice == "S")
                {
                    ServeFirstOrder();
                }
            }
            else
            {
                Console.WriteLine("Press any key to return to main menu");
                Console.ReadKey();
            }
        }

        
        static void ServeFirstOrder()
        {
            if (orderQueue.Count > 0)
            {
                Order servedOrder = orderQueue.Dequeue();
                AddLog($"Order served: {servedOrder.CustomerName} - {servedOrder.FoodItem}");

                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("       ORDER SERVED SUCCESSFULLY!");
                Console.WriteLine("=========================================");
                Console.WriteLine();
                Console.WriteLine("Served Order:");
                Console.WriteLine($"   Customer: {servedOrder.CustomerName}");
                Console.WriteLine($"   Food: {servedOrder.FoodItem}");
                Console.WriteLine($"   Amount: ${servedOrder.Amount}");
                Console.WriteLine($"   Order Time: {servedOrder.OrderTime.ToString("hh:mm:ss tt")}");
                Console.WriteLine();
                Console.WriteLine($"Remaining orders: {orderQueue.Count}");
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                ShowAllOrders(); 
            }
        }

       
        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Remove(password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}
