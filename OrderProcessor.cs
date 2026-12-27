using System;
using System.Linq;

namespace OrderManagement
{
    public class OrderProcessor
    {
        private readonly OrderHistory _history = new();

        public decimal ProcessOrder(OrderRequest request)
        {
            OrderPrinter.PrintHeader();

            string error = OrderValidator.GetValidationError(request);

            if (error != null)
            {
                Console.WriteLine(error);
                return 0;
            }

            return CompleteOrder(request);
        }

        public void ShowOrderHistory()
        {
            _history.Show();
        }

        private decimal CompleteOrder(OrderRequest request)
        {
            OrderSummary summary = CreateSummary(request);

            PrintReceipt(request, summary);
            _history.Save(request, summary);
            SendEmailIfRequested(request);

            OrderPrinter.PrintFooter();

            return summary.FinalAmount;
        }

        private static OrderSummary CreateSummary(OrderRequest request)
        {
            decimal subtotal = request.Items.Sum(item => item.LineTotal);

            return new OrderSummary
            {
                OrderId = Guid.NewGuid().ToString(),
                Subtotal = subtotal,
                Discount = DiscountCalculator.Calculate(
                    subtotal, request.DiscountCode)
            };
        }

        private static void PrintReceipt(
            OrderRequest request, OrderSummary summary)
        {
            OrderPrinter.PrintPaymentMethod(request.PaymentMethod);
            OrderPrinter.PrintCustomerDetails(request);
            OrderPrinter.PrintItems(request.Items);

            UpdateInventoryIfRequested(request);

            OrderPrinter.PrintTotals(summary);
        }

        private static void UpdateInventoryIfRequested(OrderRequest request)
        {
            if (!request.UpdateInventory)
                return;

            foreach (var item in request.Items)
            {
                item.ReduceStock();
            }
        }

        private static void SendEmailIfRequested(OrderRequest request)
        {
            if (!request.SendEmail)
                return;

            EmailService.SendConfirmation(request.Email);
        }
    }
}