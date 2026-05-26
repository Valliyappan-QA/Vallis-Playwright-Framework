Feature: Product
Product related scenarios for the SauceDemo application

  Background:
    Given User is on the SauceDemo login page
    When User enters username "standard_user"
    And User enters password "secret_sauce"
    And User clicks on login button
    Then User should see "Inventory page is displayed"

  @product @smoke
  Scenario: View products list
    When User views the products list
    Then The products grid is displayed

  @product
  Scenario: Add a product to the cart
    When User adds the product "Sauce Labs Backpack" to the cart
    Then The cart badge shows "1"

  @product
  Scenario: Remove a product from the cart
    Given The product "Sauce Labs Backpack" is in the cart
    When User removes the product "Sauce Labs Backpack" from the cart
    Then The cart badge shows "0"

  @product @smoke
  Scenario: Open product details
    When User opens the product "Sauce Labs Backpack"
    Then The product details for "Sauce Labs Backpack" are displayed

  @product
  Scenario: Filter products by price (low to high)
    When User applies the filter "Price (low to high)"
    Then Products are sorted by increasing price

