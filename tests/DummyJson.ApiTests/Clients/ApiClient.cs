using Microsoft.Playwright;
using DummyJson.ApiTests.Configuration;

namespace DummyJson.ApiTests.Clients;

public sealed class ApiClient
{
    private IPlaywright? _playwright;
    private IAPIRequestContext? _context;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();

        _context = await _playwright.APIRequest.NewContextAsync(
            new APIRequestNewContextOptions
            {
                BaseURL = ApiSettings.BaseUrl,
                Timeout = ApiSettings.TimeoutMs,
                FailOnStatusCode = false
            });
    }

    public IAPIRequestContext Request =>
        _context ?? throw new InvalidOperationException(
            "API request context is not initialized.");

    public async Task DisposeAsync()
    {
        try
        {
            if (_context is not null)
                await _context.DisposeAsync();
        }
        finally
        {
            _playwright?.Dispose();
            _context = null;
            _playwright = null;
        }
    }
}
