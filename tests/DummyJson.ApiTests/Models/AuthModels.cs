namespace DummyJson.ApiTests.Models;

public sealed record LoginRequest(
    string Username,
    string Password,
    int ExpiresInMins);

public sealed record LoginResponse(
    int Id,
    string Username,
    string FirstName,
    string LastName,
    string AccessToken);

public sealed record AuthenticatedUser(
    int Id,
    string FirstName,
    string LastName);
