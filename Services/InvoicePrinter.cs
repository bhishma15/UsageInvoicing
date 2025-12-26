using UsageInvoicing.Models;

namespace UsageInvoicing.Services
{
    public class InvoicePrinter
    {
        public static void Print(
            UsageEntry entry,
            decimal api,
            decimal storage,
            decimal compute,
            decimal total)
        {
            Console.WriteLine($"Invoice for Customer: {entry.CustomerId}");
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"API Calls: {entry.ApiCalls} calls -> ${api:F2}");
            Console.WriteLine($"Storage: {entry.StorageGb} GB -> ${storage:F2}");
            Console.WriteLine($"Compute Time: {entry.ComputeMinutes} minutes -> ${compute:F2}");
            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Total Due: ${total:F2}");
            Console.WriteLine();
        }
    }
}

