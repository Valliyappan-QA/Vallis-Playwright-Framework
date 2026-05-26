Feature: Login
Login functionality for SauceDemo application

  Background:
    Given User is on the SauceDemo login page

  @login @smoke
  Scenario Outline: Validate login functionality with multiple credential combinations
    When User enters username "<username>"
    And User enters password "<password>"
    And User clicks on login button
    Then User should see "<expected_result>"

    Examples:
      | username          | password        | expected_result                           |
      | standard_user     | secret_sauce    | Inventory page is displayed               |
      | problem_user      | secret_sauce    | Inventory page is displayed               |
      | invalid_user      | secret_sauce    | Username and password do not match        |
      | standard_user     | wrong_password  | Username and password do not match        |
      | locked_out_user   | secret_sauce    | Sorry, this user has been locked out.     |
      |                   | secret_sauce    | Username is required                      |
      | standard_user     |                 | Password is required                      |
      |                   |                 | Username is required                      |