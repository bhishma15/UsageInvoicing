namespace UsageInvoicing.Models
{
    public class UsageEntry
    {
        public string CustomerId { get; set; } = string.Empty;
        public int ApiCalls { get; set; }
        public decimal StorageGb { get; set; }
        public int ComputeMinutes { get; set; }
    }
}

