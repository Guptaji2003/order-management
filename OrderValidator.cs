using System.Collections.Generic;
using System.Linq;

namespace OrderManagement
{
    public static class OrderValidator
    {
        private static readonly string[] SupportedPaymentMethods =
        {
            "Cash", "Card", "UPI"
        };

        public static string GetValidationError(OrderRequest request)
        {
            return GetRequestError(request) ?? GetItemError(request.Items);
        }

        private static string GetRequestError(OrderRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return "Order items cannot be empty.";

            if (string.IsNullOrEmpty(request.CustomerName))
                return "Customer name is required.";

            if (string.IsNullOrEmpty(request.Email))
                return "Email is required.";

            if (string.IsNullOrEmpty(request.Address))
                return "Address is required.";

            if (!SupportedPaymentMethods.Contains(request.PaymentMethod))
                return "Invalid payment method.";

            return null;
        }

        private static string GetItemError(List<OrderItem> items)
        {
            foreach (var item in items)
            {
                if (!item.HasValidDetails)
                    return "Invalid product details.";

                if (!item.HasSufficientStock)
                    return $"Insufficient stock for {item.ProductName}";
            }

            return null;
        }
    }
}