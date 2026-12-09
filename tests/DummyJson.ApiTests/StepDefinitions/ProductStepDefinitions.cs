using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Playwright;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Support;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class ProductStepDefinitions
{
    private readonly ApiClient _client;
    private IAPIResponse? _response;
    private string? _searchTitle;
    private int _limit;
    private int _skip;

    public ProductStepDefinitions(ApiClient client)
    {
        _client = client;
    }

    [When("the product {string} is searched for")]
    public async Task WhenProductIsSearchedFor(string title)
    {
        _searchTitle = title;

        _response = await _client.Request.GetAsync(
            $"/products/search?q={Uri.EscapeDataString(title)}");
    }

    [Then("the product response status should be {int}")]
    public void ThenProductStatusShouldBe(int expected)
    {
        JsonResponse.AssertStatus(_response, expected);
    }

    [Then(@"^the matching product should have ID (\d+) and price (\d+\.\d+)$")]
    public async Task ThenMatchingProductShouldHave(
        int expectedId, string expectedPrice)
    {
        var body = await JsonResponse.ReadAsync(_response!);

        var matches = body["products"]!.AsArray()
            .Where(product =>
                product!["title"]!.GetValue<string>()
                == _searchTitle)
            .ToList();

        Assert.That(matches.Count, Is.EqualTo(1),
            "Expected exactly one matching product.");

        var product = matches.Single()!;

        Assert.Multiple(() =>
        {
            Assert.That(product["id"]!.GetValue<int>(),
                Is.EqualTo(expectedId));

            Assert.That(product["price"]!.GetValue<decimal>(),
                Is.EqualTo(ParsePrice(expectedPrice)));
        });
    }

    [When("products are requested with limit {int} and skip {int}")]
    public async Task WhenProductsArePaginated(
        int limit, int skip)
    {
        _limit = limit;
        _skip = skip;

        _response = await _client.Request.GetAsync(
            $"/products?limit={limit}&skip={skip}");
    }

    [Then("exactly one product should be returned")]
    public async Task ThenExactlyOneProductShouldBeReturned()
    {
        var body = await JsonResponse.ReadAsync(_response!);

        Assert.That(body["products"]!.AsArray().Count,
            Is.EqualTo(1));
    }

    [Then(@"^the product should have ID (\d+) title ""([^""]+)"" and price (\d+\.\d+)$")]
    public async Task ThenProductShouldHaveDetails(
        int expectedId, string expectedTitle,
        string expectedPrice)
    {
        var body = await JsonResponse.ReadAsync(_response!);
        var product = body["products"]!.AsArray().Single()!;

        Assert.Multiple(() =>
        {
            Assert.That(product["id"]!.GetValue<int>(),
                Is.EqualTo(expectedId));

            Assert.That(product["title"]!.GetValue<string>(),
                Is.EqualTo(expectedTitle));

            Assert.That(product["price"]!.GetValue<decimal>(),
                Is.EqualTo(ParsePrice(expectedPrice)));
        });
    }

    [Then("the pagination metadata should match the request")]
    public async Task ThenPaginationMetadataShouldMatch()
    {
        var body = await JsonResponse.ReadAsync(_response!);

        Assert.Multiple(() =>
        {
            Assert.That(body["limit"]!.GetValue<int>(),
                Is.EqualTo(_limit));

            Assert.That(body["skip"]!.GetValue<int>(),
                Is.EqualTo(_skip));
        });
    }

    [When("product {int} is updated with title {string}")]
    public async Task WhenProductTitleIsUpdated(
        int id, string title)
    {
        _response = await _client.Request.PatchAsync(
            $"/products/{id}",
            new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(new { title }),

                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            });
    }

    [Then("the response should contain product {int} with title {string}")]
    public async Task ThenUpdatedProductShouldMatch(
        int expectedId, string expectedTitle)
    {
        var body = await JsonResponse.ReadAsync(_response!);

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.EqualTo(expectedId));

            Assert.That(body["title"]!.GetValue<string>(),
                Is.EqualTo(expectedTitle));
        });
    }

    private static decimal ParsePrice(string value)
    {
        return decimal.Parse(
            value, CultureInfo.InvariantCulture);
    }
}
