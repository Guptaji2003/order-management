using System;
using System.Collections.Generic;

namespace OrderManagement
{
    public static class OrderPrinter
    {
        private const string DoubleLine = "================================";
        private const string SingleLine = "--------------------------------";

        public static void PrintHeader()
        {
            Console.WriteLine(DoubleLine);
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine(DoubleLine);
        }

        public static void PrintPaymentMethod(string paymentMethod)
        {
            Console.WriteLine($"{paymentMethod} payment selected.");
        }

        public static void PrintCustomerDetails(OrderRequest request)
        {
            Console.WriteLine(SingleLine);
            Console.WriteLine($"Customer: {request.CustomerName}");
            Console.WriteLine($"Email: {request.Email}");
            Console.WriteLine($"Address: {request.Address}");
            Console.WriteLine($"Payment: {request.PaymentMethod}");
            Console.WriteLine(SingleLine);
        }

        public static void PrintItems(List<OrderItem> items)
        {
            foreach (var item in items)
            {
                Console.WriteLine(
                    $"{item.ProductName} | {item.Quantity} | {item.Price} | {item.LineTotal}");
            }
        }

        public static void PrintTotals(OrderSummary summary)
        {
            Console.WriteLine(SingleLine);
            Console.WriteLine($"Subtotal: {summary.Subtotal}");
            Console.WriteLine($"Discount: {summary.Discount}");
            Console.WriteLine($"Final Amount: {summary.FinalAmount}");
            Console.WriteLine($"Order ID: {summary.OrderId}");
        }

        public static void PrintFooter()
        {
            Console.WriteLine("Order processed successfully.");
            Console.WriteLine(DoubleLine);
        }
    }
}