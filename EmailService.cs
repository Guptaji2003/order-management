using System;

namespace OrderManagement
{
    public static class EmailService
    {
        public static void SendConfirmation(string email)
        {
            Console.WriteLine($"Sending confirmation email to {email}");
            Console.WriteLine("Email sent successfully.");
        }
    }
}