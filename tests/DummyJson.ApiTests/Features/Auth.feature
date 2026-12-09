@Auth
Feature: Authentication
    As an API consumer
    I want to authenticate and retrieve my account details
    So that I can verify access to protected resources

    @TC01
    Scenario: Authenticate a valid user and store the access token
        Given valid DummyJSON user credentials
        When the user authenticates
        Then the authentication response status should be 200
        And a valid access token should be stored

    @TC02
    Scenario: Retrieve the current authenticated user
        Given a successfully authenticated DummyJSON user
        When the current user details are requested
        Then the current user response status should be 200
        And the authenticated user ID and names should match the expected details
