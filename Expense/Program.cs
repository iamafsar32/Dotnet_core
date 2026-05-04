using System;
using System.Collections;

class Menucard
{
    public static void Main()
    {
        int total = 0;
        int choice;

        while (true)
        {
            Console.WriteLine("Menu: ");
            Console.WriteLine("1. Idly - 10");
            Console.WriteLine("2. Dosa - 45");
            Console.WriteLine("3. Chapathi - 20");
            Console.WriteLine("4. Pongal - 40");
            Console.WriteLine("5. Porata - 20");
            Console.WriteLine("6. Poori - 25");
            Console.WriteLine("7. vada - 7");
            Console.WriteLine("8. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    total = total + 10;
                    break;
                case 2:
                    total = total + 45;
                    break;
                case 3:
                    total = total + 20;
                    break;
                case 4:
                    total = total + 40;
                    break;
                case 5:
                    total = total + 20;
                    break;
                case 6:
                    total = total + 25;
                    break;
                case 7:
                    total = total + 7;
                    break;
                case 8:
                    Console.WriteLine("Total Bill: " + total);
                    Console.WriteLine("GST: " + (total * 0.18));
                    Console.WriteLine("Today Offer: " + (total * 0.10));
                    double finaltotal = total + (total * 0.18) - (total * 0.10);
                    Console.WriteLine("Total Amount: " + finaltotal);

                    Console.WriteLine("Cash Or Card: ");
                    string payment = Console.ReadLine();
                    if (payment.ToLower() == "cash")
                    {
                        Console.WriteLine("Please Pay: " + finaltotal);
                        int cash = int.Parse(Console.ReadLine());
                    if (cash >= finaltotal)
                    {
                        Console.WriteLine("Payment Successful!");
                    }
                    else
                    {
                        Console.WriteLine("Insufficient Funds!");
                    }
                    
                }
                
            else if (payment == "Card")
            {
                Console.WriteLine("Please Swipe Your Card Here...");
                Console.WriteLine("Payment Successful!");
            }
            break;
                    
            }
            
        }
    }
}
