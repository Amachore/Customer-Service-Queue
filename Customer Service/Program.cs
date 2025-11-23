using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer_Service
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> CustomerQueue = new Queue<string>();
            bool running = true;
            Console.WriteLine("Welcome to Amachore's Customer Service Queue System.");
            while (running)
            {
                Console.WriteLine("\nChoose your option:");
                Console.WriteLine("1. Add Customer to Queue");
                Console.WriteLine("2. Serve Next Customer");
                Console.WriteLine("3. View Current Queue");
                Console.WriteLine("4. Exit");

                string answer = Console.ReadLine();
                answer = answer.Trim();

                switch (answer)
                {
                    case "1":
                        Console.WriteLine("Enter Customer Name:");
                        string customerName = Console.ReadLine();
                        customerName = customerName.Trim();
                        CustomerQueue.Enqueue(customerName);
                        Console.WriteLine(customerName + " added to the queue.");
                        break;

                    case "2":
                        if (CustomerQueue.Count > 0)
                        {
                            string served = CustomerQueue.Dequeue();
                            Console.WriteLine("Serving " + served + "...");
                        }
                        else
                        {
                            Console.WriteLine("No customers in queue.");
                        }
                        break;

                    case "3":
                        if (CustomerQueue.Count > 0)
                        {
                            Console.WriteLine("Queue: " + string.Join(", ", CustomerQueue));
                        }
                        else
                        {
                            Console.WriteLine("Queue is empty.");
                        }
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}