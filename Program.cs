using UsageInvoicing.Services;

namespace UsageInvoicing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var filePath = args.Length > 0
                ? args[0]
                : "usage-data.json";

            var entries = InputLoader.Load(filePath);

            foreach (var entry in entries)
            {
                var (api, storage, compute, total) =
                    InvoiceCalculator.Calculate(entry);

                InvoicePrinter.Print(entry, api, storage, compute, total);
            }
        }
    }
}

