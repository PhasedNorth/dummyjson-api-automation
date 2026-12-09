@Cart
Feature: Cart management
    As an API consumer
    I want to create and delete shopping carts
    So that I can validate cart operations and discount calculations

    @TC08
    Scenario: Add five products and validate the total discount percentage
        Given five products with known prices and discount percentages
        When the products are added to a cart for user 1
        Then the cart response status should be 201
        And the cart should contain all five requested products
        And the product prices and discount percentages should match the expected values
        And the cart discount calculations should match the expected values

    @TC09
    Scenario: Delete an existing cart
        When cart 1 is deleted
        Then the cart response status should be 200
        And cart 1 should be marked as deleted
        And the deletion timestamp should be valid
