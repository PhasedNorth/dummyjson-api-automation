namespace DummyJson.ApiTests.TestData;

public sealed record CartProductData(
    int Id,
    int Quantity,
    decimal Price,
    decimal DiscountPercentage,
    decimal DiscountedPrice);

public static class CartTestData
{
    public static IReadOnlyList<CartProductData> Products =>
        new[]
        {
            new CartProductData(1, 1, 9.99m, 10.48m, 9.00m),
            new CartProductData(2, 1, 19.99m, 18.19m, 16.00m),
            new CartProductData(3, 1, 14.99m, 9.84m, 14.00m),
            new CartProductData(4, 1, 12.99m, 12.16m, 11.00m),
            new CartProductData(5, 1, 8.99m, 11.44m, 8.00m)
        };

    public const decimal ExpectedTotal = 66.95m;
    public const decimal ExpectedDiscountedTotal = 58.00m;
    public const decimal ExpectedDiscountAmount = 8.95m;

    // Sum of individual product discount rates,
    // expressed in percentage points.
    public const decimal ExpectedDiscountPercentageSum = 62.11m;

    // Effective discount based on returned cart totals.
    public const decimal ExpectedEffectiveDiscountPercentage = 13.37m;
}
