using UsageInvoicing.Constants;
using UsageInvoicing.Models;

namespace UsageInvoicing.Services
{
    public class InvoiceCalculator
    {
        public static (decimal api, decimal storage, decimal compute, decimal total)
            Calculate(UsageEntry entry)
        {
            decimal apiCost;

            if (entry.ApiCalls <= PricingConstants.ApiFirstTierLimit)
            {
                apiCost = entry.ApiCalls * PricingConstants.ApiFirstTierRate;
            }
            else
            {
                var firstTierCost =
                    PricingConstants.ApiFirstTierLimit * PricingConstants.ApiFirstTierRate;

                var secondTierCalls = entry.ApiCalls - PricingConstants.ApiFirstTierLimit;
                var secondTierCost =
                    secondTierCalls * PricingConstants.ApiSecondTierRate;

                apiCost = firstTierCost + secondTierCost;
            }

            var storageCost = entry.StorageGb * PricingConstants.StorageRatePerGb;
            var computeCost = entry.ComputeMinutes * PricingConstants.ComputeRatePerMinute;
            var total = apiCost + storageCost + computeCost;

            return (apiCost, storageCost, computeCost, total);
        }
    }
}

