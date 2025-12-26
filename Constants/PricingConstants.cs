namespace UsageInvoicing.Constants
{
    public static class PricingConstants
    {
        public const int ApiFirstTierLimit = 10_000;
        public const decimal ApiFirstTierRate = 0.01m;
        public const decimal ApiSecondTierRate = 0.008m;
        public const decimal StorageRatePerGb = 0.25m;
        public const decimal ComputeRatePerMinute = 0.05m;
    }
}

