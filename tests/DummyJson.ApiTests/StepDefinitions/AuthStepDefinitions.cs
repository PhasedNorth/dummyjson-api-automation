using System.Text.Json;
using Microsoft.Playwright;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.TestData;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class AuthStepDefinitions
{
    private readonly ApiClient _client;

    private LoginRequest? _credentials;
    private IAPIResponse? _loginResponse;
    private IAPIResponse? _userResponse;
    private string? _accessToken;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public AuthStepDefinitions(ApiClient client)
    {
        _client = client;
    }

    [Given("valid DummyJSON user credentials")]
    public void GivenValidCredentials()
    {
        _credentials = new LoginRequest(
            AuthTestData.Username,
            AuthTestData.Password,
            AuthTestData.TokenExpiryMinutes);
    }

    [When("the user authenticates")]
    public async Task WhenTheUserAuthenticates()
    {
        var credentials = _credentials
            ?? throw new InvalidOperationException(
                "Credentials have not been initialized.");

        _loginResponse = await _client.Request.PostAsync(
            "/auth/login",
            new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(
                    credentials, JsonOptions),
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            });
    }

    [Then("the authentication response status should be {int}")]
    public void ThenAuthenticationStatusShouldBe(int expected)
    {
        Assert.That(_loginResponse, Is.Not.Null);
        Assert.That(_loginResponse!.Status, Is.EqualTo(expected),
            "Unexpected authentication HTTP status.");
    }

    [Then("a valid access token should be stored")]
    public async Task ThenAccessTokenShouldBeStored()
    {
        Assert.That(_loginResponse, Is.Not.Null);

        var result = JsonSerializer.Deserialize<LoginResponse>(
            await _loginResponse!.TextAsync(), JsonOptions);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.AccessToken, Is.Not.Null.And.Not.Empty);
        Assert.That(result.Username, Is.EqualTo(AuthTestData.Username));

        _accessToken = result.AccessToken;
    }

    [Given("a successfully authenticated DummyJSON user")]
    public async Task GivenAuthenticatedUser()
    {
        GivenValidCredentials();
        await WhenTheUserAuthenticates();
        ThenAuthenticationStatusShouldBe(200);
        await ThenAccessTokenShouldBeStored();
    }

    [When("the current user details are requested")]
    public async Task WhenCurrentUserDetailsAreRequested()
    {
        if (string.IsNullOrWhiteSpace(_accessToken))
            throw new InvalidOperationException(
                "Authentication is required.");

        _userResponse = await _client.Request.GetAsync(
            "/auth/me",
            new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {_accessToken}"
                }
            });
    }

    [Then("the current user response status should be {int}")]
    public void ThenCurrentUserStatusShouldBe(int expected)
    {
        Assert.That(_userResponse, Is.Not.Null);
        Assert.That(_userResponse!.Status, Is.EqualTo(expected),
            "Unexpected current user HTTP status.");
    }

    [Then("the authenticated user ID and names should match the expected details")]
    public async Task ThenUserDetailsShouldMatch()
    {
        Assert.That(_userResponse, Is.Not.Null);

        var user = JsonSerializer.Deserialize<AuthenticatedUser>(
            await _userResponse!.TextAsync(), JsonOptions);

        Assert.That(user, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(user!.Id,
                Is.EqualTo(AuthTestData.ExpectedUserId));

            Assert.That(user.FirstName,
                Is.EqualTo(AuthTestData.ExpectedFirstName));

            Assert.That(user.LastName,
                Is.EqualTo(AuthTestData.ExpectedLastName));
        });
    }
}
