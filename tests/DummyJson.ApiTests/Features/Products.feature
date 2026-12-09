@Products
Feature: Product management
    As an API consumer
    I want to retrieve and update products
    So that I can validate product information

    @TC05
    Scenario: Verify the price of iPhone 13 Pro
        When the product "iPhone 13 Pro" is searched for
        Then the product response status should be 200
        And the matching product should have ID 123 and price 1099.99

    @TC06
    Scenario: Retrieve only the fifteenth product using pagination
        When products are requested with limit 1 and skip 14
        Then the product response status should be 200
        And exactly one product should be returned
        And the product should have ID 15 title "Wooden Bathroom Sink With Mirror" and price 799.99
        And the pagination metadata should match the request

    @TC07
    Scenario: Update the title of product 121
        When product 121 is updated with title "iPhone 5s - QA Test Update"
        Then the product response status should be 200
        And the response should contain product 121 with title "iPhone 5s - QA Test Update"
