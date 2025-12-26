using System.Text.Json;
using UsageInvoicing.Models;

namespace UsageInvoicing.Services
{
    public class InputLoader
    {
        public static IEnumerable<UsageEntry> Load(string filePath)
        {
            var validEntries = new List<UsageEntry>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return validEntries;
            }

            var json = File.ReadAllText(filePath);
            var document = JsonDocument.Parse(json);

            foreach (var element in document.RootElement.EnumerateArray())
            {
                try
                {
                    if (!element.TryGetProperty("CustomerId", out var customerIdProp) ||
                        customerIdProp.ValueKind != JsonValueKind.String ||
                        string.IsNullOrWhiteSpace(customerIdProp.GetString()))
                    {
                        LogSkip(element, "Invalid CustomerId");
                        continue;
                    }

                    if (!TryGetInt(element, "API_Calls", out int apiCalls) ||
                        !TryGetDecimal(element, "Storage_GB", out decimal storageGb) ||
                        !TryGetInt(element, "Compute_Minutes", out int computeMinutes))
                    {
                        LogSkip(element, customerIdProp.GetString());
                        continue;
                    }

                    validEntries.Add(new UsageEntry
                    {
                        CustomerId = customerIdProp.GetString()!,
                        ApiCalls = apiCalls,
                        StorageGb = storageGb,
                        ComputeMinutes = computeMinutes
                    });
                }
                catch
                {
                    LogSkip(element, "Unknown");
                }
            }

            return validEntries;
        }

        private static bool TryGetInt(JsonElement element, string name, out int value)
        {
            value = 0;
            return element.TryGetProperty(name, out var prop) &&
                   prop.ValueKind == JsonValueKind.Number &&
                   prop.TryGetInt32(out value);
        }

        private static bool TryGetDecimal(JsonElement element, string name, out decimal value)
        {
            value = 0;
            return element.TryGetProperty(name, out var prop) &&
                   prop.ValueKind == JsonValueKind.Number &&
                   prop.TryGetDecimal(out value);
        }

        private static void LogSkip(JsonElement element, string customerId)
        {
            Console.WriteLine(
                $"Skipped invalid entry: Missing or invalid fields for CustomerId: {customerId}"
            );
        }
    }
}

