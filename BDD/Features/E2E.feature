Feature: End-to-end
A basic end-to-end purchase flow on SauceDemo

  @e2e @smoke
  Scenario: Purchase a product and complete checkout
    Given User is on the SauceDemo login page
    When User logs in as "standard_user" with password "secret_sauce"
    And User adds the product "Sauce Labs Backpack" to the cart
    And User proceeds to checkout with first name "Valli" last name "V" postal code "40000"
    Then Order confirmation page is displayed
