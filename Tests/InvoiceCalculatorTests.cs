using UsageInvoicing.Models;
using UsageInvoicing.Services;
using Xunit;

public class InvoiceCalculatorTests
{
    [Fact]
    public void CalculatesApiTiersCorrectly()
    {
        var entry = new UsageEntry
        {
            CustomerId = "TEST",
            ApiCalls = 12000,
            StorageGb = 0,
            ComputeMinutes = 0
        };

        var (api, _, _, _) = InvoiceCalculator.Calculate(entry);

        Assert.Equal(116m, api);
        // 10,000 * 0.01 = 100
        // 2,000 * 0.008 = 16
    }
}

