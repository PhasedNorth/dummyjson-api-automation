using System.Text.Json.Nodes;
using Microsoft.Playwright;

namespace DummyJson.ApiTests.Support;

public static class JsonResponse
{
    public static async Task<JsonObject> ReadAsync(
        IAPIResponse response)
    {
        var content = await response.TextAsync();

        return JsonNode.Parse(content) as JsonObject
            ?? throw new InvalidOperationException(
                "Expected a JSON response object.");
    }

    public static void AssertStatus(
        IAPIResponse? response, int expected)
    {
        Assert.That(response, Is.Not.Null);

        Assert.That(response!.Status,
            Is.EqualTo(expected),
            "Unexpected HTTP response status.");
    }
}
