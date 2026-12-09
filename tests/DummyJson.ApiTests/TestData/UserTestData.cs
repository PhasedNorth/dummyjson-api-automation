using System.Text.Json.Nodes;

namespace DummyJson.ApiTests.TestData;

public static class UserTestData
{
    public static JsonObject CreateNewUser()
    {
        return new JsonObject
        {
            ["firstName"] = "Alex",
            ["lastName"] = "Tester",
            ["age"] = 35,
            ["gender"] = "male",

            ["hair"] = new JsonObject
            {
                ["color"] = "Brown",
                ["type"] = "Curly"
            },

            ["address"] = new JsonObject
            {
                ["address"] = "100 Test Street",
                ["city"] = "London",
                ["state"] = "Greater London",
                ["stateCode"] = "GL",
                ["postalCode"] = "SW1A 1AA",

                ["coordinates"] = new JsonObject
                {
                    ["lat"] = 51.5074m,
                    ["lng"] = -0.1278m
                },

                ["country"] = "United Kingdom"
            }
        };
    }
}
