using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Playwright;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Support;
using DummyJson.ApiTests.TestData;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CartStepDefinitions
{
    private readonly ApiClient _client;
    private IAPIResponse? _response;
    private IReadOnlyList<CartProductData>? _products;
    private int _userId;

    public CartStepDefinitions(ApiClient client)
    {
        _client = client;
    }

    [Given("five products with known prices and discount percentages")]
    public void GivenFiveProducts()
    {
        _products = CartTestData.Products;

        Assert.That(_products.Count, Is.EqualTo(5));
    }

    [When("the products are added to a cart for user {int}")]
    public async Task WhenProductsAreAddedToCart(int userId)
    {
        _userId = userId;

        var products = _products
            ?? throw new InvalidOperationException(
                "Cart test data has not been initialized.");

        var payload = new
        {
            userId,

            products = products.Select(product => new
            {
                id = product.Id,
                quantity = product.Quantity
            })
        };

        _response = await _client.Request.PostAsync(
            "/carts/add",
            new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(payload),

                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            });
    }

    [Then("the cart response status should be {int}")]
    public void ThenCartResponseStatusShouldBe(int expected)
    {
        JsonResponse.AssertStatus(_response, expected);
    }

    [Then("the cart should contain all five requested products")]
    public async Task ThenCartShouldContainAllProducts()
    {
        var body = await JsonResponse.ReadAsync(_response!);
        var products = body["products"]!.AsArray();

        var expectedProducts = _products!;

        var actualIds = products.Select(
            product => product!["id"]!.GetValue<int>())
            .ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.GreaterThan(0));

            Assert.That(body["userId"]!.GetValue<int>(),
                Is.EqualTo(_userId));

            Assert.That(body["totalProducts"]!.GetValue<int>(),
                Is.EqualTo(expectedProducts.Count));

            Assert.That(body["totalQuantity"]!.GetValue<int>(),
                Is.EqualTo(expectedProducts.Sum(
                    product => product.Quantity)));

            Assert.That(products.Count,
                Is.EqualTo(expectedProducts.Count));

            Assert.That(actualIds, Is.Unique);

            Assert.That(actualIds,
                Is.EquivalentTo(expectedProducts.Select(
                    product => product.Id)));
        });
    }

    [Then("the product prices and discount percentages should match the expected values")]
    public async Task ThenProductDiscountsShouldMatch()
    {
        var body = await JsonResponse.ReadAsync(_response!);
        var products = body["products"]!.AsArray();

        foreach (var expected in _products!)
        {
            var product = products.Single(item =>
                item!["id"]!.GetValue<int>() == expected.Id)!;

            Assert.Multiple(() =>
            {
                Assert.That(
                    product["quantity"]!.GetValue<int>(),
                    Is.EqualTo(expected.Quantity),
                    $"Quantity mismatch for product {expected.Id}");

                Assert.That(
                    product["price"]!.GetValue<decimal>(),
                    Is.EqualTo(expected.Price),
                    $"Price mismatch for product {expected.Id}");

                Assert.That(
                    product["total"]!.GetValue<decimal>(),
                    Is.EqualTo(expected.Price * expected.Quantity),
                    $"Line total mismatch for product {expected.Id}");

                Assert.That(
                    product["discountPercentage"]!.GetValue<decimal>(),
                    Is.EqualTo(expected.DiscountPercentage),
                    $"Discount rate mismatch for product {expected.Id}");

                Assert.That(
                    product["discountedPrice"]!.GetValue<decimal>(),
                    Is.EqualTo(expected.DiscountedPrice),
                    $"Discounted price mismatch for product {expected.Id}");
            });
        }
    }

    [Then("the cart discount calculations should match the expected values")]
    public async Task ThenCartDiscountCalculationsShouldMatch()
    {
        var body = await JsonResponse.ReadAsync(_response!);
        var products = body["products"]!.AsArray();

        decimal total = body["total"]!.GetValue<decimal>();

        decimal discountedTotal =
            body["discountedTotal"]!.GetValue<decimal>();

        decimal discountAmount = total - discountedTotal;

        decimal percentageSum = products.Sum(product =>
            product!["discountPercentage"]!.GetValue<decimal>());

        decimal calculatedTotal = products.Sum(product =>
            product!["total"]!.GetValue<decimal>());

        decimal calculatedDiscountedTotal = products.Sum(product =>
            product!["discountedPrice"]!.GetValue<decimal>());

        Assert.That(total, Is.GreaterThan(0m),
            "Cart total must be positive.");

        decimal effectiveDiscountPercentage = decimal.Round(
            discountAmount / total * 100m,
            2,
            MidpointRounding.AwayFromZero);

        Assert.Multiple(() =>
        {
            Assert.That(total,
                Is.EqualTo(CartTestData.ExpectedTotal));

            Assert.That(discountedTotal,
                Is.EqualTo(CartTestData.ExpectedDiscountedTotal));

            Assert.That(total,
                Is.EqualTo(calculatedTotal),
                "Cart total does not match the sum of line totals.");

            Assert.That(discountedTotal,
                Is.EqualTo(calculatedDiscountedTotal),
                "Discounted total does not match the discounted line values.");

            Assert.That(discountAmount,
                Is.EqualTo(CartTestData.ExpectedDiscountAmount));

            Assert.That(percentageSum,
                Is.EqualTo(CartTestData.ExpectedDiscountPercentageSum),
                "Sum of product discount percentages is incorrect.");

            Assert.That(effectiveDiscountPercentage,
                Is.EqualTo(CartTestData.ExpectedEffectiveDiscountPercentage),
                "Effective cart discount percentage is incorrect.");
        });
    }

    [When("cart {int} is deleted")]
    public async Task WhenCartIsDeleted(int cartId)
    {
        _response = await _client.Request.DeleteAsync(
            $"/carts/{cartId}");
    }

    [Then("cart {int} should be marked as deleted")]
    public async Task ThenCartShouldBeMarkedAsDeleted(int expectedId)
    {
        var body = await JsonResponse.ReadAsync(_response!);

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.EqualTo(expectedId));

            Assert.That(body["isDeleted"]!.GetValue<bool>(),
                Is.True);
        });
    }

    [Then("the deletion timestamp should be valid")]
    public async Task ThenDeletionTimestampShouldBeValid()
    {
        var body = await JsonResponse.ReadAsync(_response!);

        var timestamp = body["deletedOn"]?.GetValue<string>();

        Assert.That(timestamp, Is.Not.Null.And.Not.Empty);

        bool validTimestamp = DateTimeOffset.TryParse(
            timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var deletedOn);

        Assert.That(validTimestamp, Is.True,
            "Deletion timestamp is not a valid date and time.");

        Assert.That(deletedOn.Offset, Is.EqualTo(TimeSpan.Zero),
            "Deletion timestamp should be expressed in UTC.");
    }
}
