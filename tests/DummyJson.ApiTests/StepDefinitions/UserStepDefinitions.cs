using System.Text.Json.Nodes;
using Microsoft.Playwright;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Support;
using DummyJson.ApiTests.TestData;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class UserStepDefinitions
{
    private readonly ApiClient _client;
    private IAPIResponse? _response;
    private JsonObject? _newUser;

    public UserStepDefinitions(ApiClient client)
    {
        _client = client;
    }

    [When("users with red hair are requested")]
    public async Task WhenRedHairUsersAreRequested()
    {
        _response = await _client.Request.GetAsync(
            "/users/filter?key=hair.color&value=Red&limit=0");
    }

    [Then("the user response status should be {int}")]
    public void ThenUserResponseStatusShouldBe(int expected)
    {
        JsonResponse.AssertStatus(_response, expected);
    }

    [Then("exactly {int} users with red hair should be returned")]
    public async Task ThenRedHairUsersShouldBeReturned(
        int expected)
    {
        var body = await JsonResponse.ReadAsync(_response!);
        var users = body["users"]!.AsArray();

        Assert.Multiple(() =>
        {
            Assert.That(body["total"]!.GetValue<int>(),
                Is.EqualTo(expected));

            Assert.That(users.Count,
                Is.EqualTo(expected));

            var ids = users.Select(
                user => user!["id"]!.GetValue<int>());

            Assert.That(ids, Is.Unique,
                "Duplicate user IDs were returned.");

            foreach (var user in users)
            {
                Assert.That(
                    user!["hair"]!["color"]!.GetValue<string>(),
                    Is.EqualTo("Red"),
                    $"Unexpected hair colour for user {user["id"]}");
            }
        });
    }

    [Given("valid new user details")]
    public void GivenValidNewUserDetails()
    {
        _newUser = UserTestData.CreateNewUser();
    }

    [When("a new user is submitted")]
    public async Task WhenNewUserIsSubmitted()
    {
        _response = await _client.Request.PostAsync(
            "/users/add",
            new APIRequestContextOptions
            {
                Data = _newUser!.ToJsonString(),

                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            });
    }

    [Then("the created user should contain all submitted details")]
    public async Task ThenCreatedUserShouldMatch()
    {
        var body = await JsonResponse.ReadAsync(_response!);

        Assert.Multiple(() =>
        {
            Assert.That(body["id"]!.GetValue<int>(),
                Is.GreaterThan(0));

            foreach (var field in _newUser!)
            {
                Assert.That(
                    JsonNode.DeepEquals(
                        field.Value, body[field.Key]),
                    Is.True,
                    $"Response mismatch for field: {field.Key}");
            }
        });
    }
}
