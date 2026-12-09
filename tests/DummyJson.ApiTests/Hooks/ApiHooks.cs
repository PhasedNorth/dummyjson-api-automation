using DummyJson.ApiTests.Clients;

namespace DummyJson.ApiTests.Hooks;

[Binding]
public sealed class ApiHooks
{
    private readonly ApiClient _client;

    public ApiHooks(ApiClient client)
    {
        _client = client;
    }

    [BeforeScenario]
    public async Task BeforeScenarioAsync()
    {
        await _client.InitializeAsync();
    }

    [AfterScenario]
    public async Task AfterScenarioAsync()
    {
        await _client.DisposeAsync();
    }
}
