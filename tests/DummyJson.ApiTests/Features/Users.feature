@Users
Feature: User management
    As an API consumer
    I want to retrieve and create users
    So that I can validate user information

    @TC03
    Scenario: Verify the number of users with red hair
        When users with red hair are requested
        Then the user response status should be 200
        And exactly 25 users with red hair should be returned

    @TC04
    Scenario: Add a new user with complete address details
        Given valid new user details
        When a new user is submitted
        Then the user response status should be 201
        And the created user should contain all submitted details
