# DummyJSON API Test Automation Framework

## Overview

A C# Behaviour-Driven Development (BDD) API test
automation framework developed to validate the
DummyJSON REST API.

The framework contains nine independent automated
test scenarios covering authentication, users,
products and shopping carts.

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET 10 | Application runtime |
| C# | Programming language |
| Playwright.NET | HTTP API request execution |
| Reqnroll | Gherkin and BDD integration |
| NUnit | Test execution and assertions |
| System.Text.Json | JSON processing |
| GitHub Actions | Continuous integration |
| Python 3 | Automated test result quality gate |
| VS Code / GitHub Codespaces | Development environment |

## Test Coverage

| ID | Resource | Scenario |
|---|---|---|
| TC01 | Auth | Authenticate and store access token |
| TC02 | Auth | Validate authenticated user details |
| TC03 | Users | Validate red-haired user count |
| TC04 | Users | Create user with full address |
| TC05 | Products | Validate iPhone 13 Pro price |
| TC06 | Products | Retrieve the fifteenth product |
| TC07 | Products | Update product 121 title |
| TC08 | Cart | Create cart and validate discounts |
| TC09 | Cart | Delete an existing cart |

## Framework Structure

    .github/workflows/    Continuous integration
    scripts/             Test result validation
    tests/DummyJson.ApiTests/
        Clients/         Playwright API client
        Configuration/   API configuration
        Features/        Gherkin scenarios
        Hooks/           Scenario lifecycle
        Models/          Authentication data models
        StepDefinitions/ BDD step implementations
        Support/         Reusable JSON utilities
        TestData/        Test fixtures and baselines

## Development Decisions

### Playwright.NET

Playwright.NET was selected to provide a reusable
HTTP API request context and support potential future
extension into browser-based automation.

No browser installation is required for the current
API-only implementation.

### Behaviour-Driven Development

Reqnroll separates business-readable Gherkin
scenarios from their technical C# implementations.

Each scenario is mapped to a specific assessment
requirement.

### Scenario Independence

Each scenario initializes and disposes of its own
Playwright API request context.

Authentication tokens are held in scenario-specific
memory. The authenticated-user scenario establishes
its own authentication prerequisites.

No scenario depends on another scenario completing
successfully.

### Assertions and Test Data

HTTP response status codes are validated before
response payload assertions.

Expected dataset values were established through
manual API discovery before automation development.

Monetary values and discount calculations use C#
decimal arithmetic.

Generated user and cart identifiers are validated
as positive integers rather than hardcoded values.

### Stateless API Behaviour

DummyJSON simulates write operations without
permanently modifying its underlying dataset.

POST, PATCH and DELETE scenarios therefore validate
the immediate response rather than expecting
changes to persist across subsequent requests.

### Cart Discount Interpretation

The cart creation response provides individual
product discount percentages and a monetary
discounted total, but no aggregate percentage field.

The framework validates both interpretations:

- Sum of individual discount rates: 62.11
  percentage points.
- Effective cart discount: 13.37%.

The effective percentage is calculated using:

    (total - discountedTotal) / total * 100

For the selected five products, the observed values are:

- Original total: 66.95
- Discounted total: 58.00
- Monetary discount: 8.95

The returned discounted line prices appear rounded.
The tests validate observed response values without
assuming an undocumented server rounding algorithm.

### Cart Deletion

The final assessment exercise refers to deleting
a "Card". This was interpreted as deleting a cart
because the exercise appears under the Cart resource.

An existing cart is used to maintain scenario
independence.

## Prerequisites

- .NET SDK 10.0.403 or a compatible later patch.
- Internet access to https://dummyjson.com.
- Python 3 for the strict test result quality gate.

## Running the Tests

From the repository root:

    dotnet restore tests/DummyJson.ApiTests/DummyJson.ApiTests.csproj --locked-mode

    dotnet build tests/DummyJson.ApiTests/DummyJson.ApiTests.csproj --configuration Release --no-restore -warnaserror

    dotnet test tests/DummyJson.ApiTests/DummyJson.ApiTests.csproj --configuration Release --no-build

## Test Result Quality Gate

Generate machine-readable test results:

    dotnet test tests/DummyJson.ApiTests/DummyJson.ApiTests.csproj --configuration Release --no-build --logger "trx;LogFileName=api-tests.trx" --results-directory TestResults

Validate the results:

    python3 scripts/verify-test-results.py TestResults/api-tests.trx

The quality gate requires exactly nine tests to be
executed and passed, with zero failures.

This prevents an apparently successful test process
from concealing missing or unimplemented scenarios.

## Continuous Integration

GitHub Actions is configured to perform:

1. SDK configuration.
2. Locked dependency restoration.
3. Release compilation with warnings treated as errors.
4. API regression execution.
5. Strict test result validation.
6. Test result artifact publication.

## Local Test Execution Results

Validated on 9 December 2026 using GitHub Codespaces
and Ubuntu 24.04 LTS.

| Metric | Result |
|---|---:|
| Total scenarios | 9 |
| Executed | 9 |
| Passed | 9 |
| Failed | 0 |
| Skipped | 0 |
| Functional pass rate | 100% |

The machine-readable TRX quality gate also passed.

## Manual API Testing Evidence

Manual API discovery was performed using curl to establish expected responses, payload structures and API behaviour before implementing the automated scenarios.

A subsequent Swagger UI walkthrough documented the OpenAPI contract and observed API responses independently of automated regression testing.

- [Manual testing evidence and results](docs/manual-testing/evidence.md)
- [TC01 authentication evidence (PDF)](docs/manual-testing/Swagger-TC01-redacted.pdf)

Authentication tokens have been redacted from the published evidence.

## Security Considerations

The authentication credentials belong to a publicly
documented DummyJSON demonstration account.

Generated access tokens are not intentionally
printed or committed to source control.

Build outputs, generated feature files and local
test result files are excluded from version control.

## Limitations

DummyJSON is an external public service.

Dataset changes, service outages and response
contract changes may affect test results.

The framework intentionally validates independently
established expected values so that unexpected
dataset changes are reported rather than silently
accepted.

The scope is limited to the nine requested scenarios.
Negative testing, performance testing and broader
security testing are outside the current scope.

## Responsible Use of AI

ChatGPT was used to generate substantial portions
of the framework implementation, Gherkin scenarios,
C# step definitions, test utilities, CI configuration
and documentation.

I performed manual API discovery, executed the
development commands, validated the API responses,
ran incremental regression tests and verified the
final nine-scenario test results.

AI-generated code and technical decisions are subject
to my review before final submission.

## Author

Nigel Spooner
