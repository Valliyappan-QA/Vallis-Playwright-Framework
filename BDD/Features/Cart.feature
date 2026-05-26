Feature: Cart
Cart related scenarios for the SauceDemo application

  Background:
    Given User is on the SauceDemo login page
    When User enters username "standard_user"
    And User enters password "secret_sauce"
    And User clicks on login button
    Then User should see "Inventory page is displayed"

  @cart @smoke
  Scenario: View empty cart
    When User opens the cart
    Then The cart is empty

  @cart
  Scenario: Add a single product to the cart and view it
    When User adds the product "Sauce Labs Backpack" to the cart
    And User opens the cart
    Then The cart contains "Sauce Labs Backpack"
    And The cart badge shows "1"

  @cart
  Scenario: Add multiple products to the cart
    When User adds the product "Sauce Labs Backpack" to the cart
    And User adds the product "Sauce Labs Bike Light" to the cart
    And User opens the cart
    Then The cart contains "Sauce Labs Backpack"
    And The cart contains "Sauce Labs Bike Light"
    And The cart badge shows "2"

  @cart
  Scenario: Remove a product from the cart via cart view
    Given The product "Sauce Labs Backpack" is in the cart
    When User opens the cart
    And User removes the product "Sauce Labs Backpack" from the cart
    Then The cart does not contain "Sauce Labs Backpack"
    And The cart badge shows "0"

  @cart
  Scenario: Proceed to checkout (happy path)
    Given The product "Sauce Labs Backpack" is in the cart
    When User opens the cart
    And User proceeds to checkout
    And User provides checkout information "Valli" "V" "40000"
    Then Order confirmation page is displayed
