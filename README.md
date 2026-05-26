# Playwright_v1_2_FULL_FINAL_COMPLETE
Playwright + Reqnroll Automation Framework (V1.2)
📌 Overview
This is a scalable and maintainable UI automation framework built using:

✅ Playwright (C#)
✅ Reqnroll (BDD)
✅ Page Object Model (POM)

The framework follows enterprise-level standards with reusable components, clean architecture, and strong separation of concerns.

🏗️ Framework Architecture
📦 project-root
 ┣ 📂 Features
 ┃ ┣ 📜 Login.feature
 ┃ ┣ 📜 Product.feature
 ┃ ┣ 📜 Cart.feature
 ┃ ┗ 📜 EndToEnd.feature
 ┣ 📂 StepDefinitions
 ┃ ┣ 📜 LoginSteps.cs
 ┃ ┣ 📜 ProductSteps.cs
 ┃ ┣ 📜 CartSteps.cs
 ┃ ┗ 📜 EndToEndSteps.cs
 ┣ 📂 Pages
 ┃ ┣ 📜 LoginPage.cs
 ┃ ┣ 📜 ProductPage.cs
 ┃ ┗ 📜 CartPage.cs
 ┣ 📂 Hooks
 ┣ 📂 Utilities
 ┣ 📂 Reports
 ┣ 📂 TestResults
 ┣ 📂 Traces
 ┣ 📜 BasePage.cs
 ┣ 📜 PlaywrightConfig.cs
 ┗ 📜 *.sln / *.csproj

✅ One-to-one mapping ensures:

Easy debugging
Clear traceability
Maintainable BDD structure

✅ Pages are reused across multiple features
Example:
EndToEnd.feature uses all 3 pages


🔄 Execution Flow
Feature File (Gherkin)
   ↓
Step Definitions (Reqnroll)
   ↓
Page Objects
   ↓
BasePage (Reusable Methods)
   ↓
Playwright Engine


⚙️ Tech Stack

Playwright for .NET
Reqnroll (BDD framework)
NUnit / xUnit (based on setup)
Allure Reporting (if integrated)
.NET 6+


🚀 Test Execution
From Visual Studio:
Open .sln
Run tests via Test Explorer


🧪 Test Strategy

✅ Feature-based execution
✅ End-to-End coverage for business flow
✅ Tag-based execution (Reqnroll tags)

Example:
@login @product @cart @e2e @smoke

📌 Design Principles
✅ Feature Layer

Represents business scenarios
Written in Gherkin (BDD format)

✅ Step Definition Layer

Maps feature steps to code
One file per feature

✅ Page Layer

Contains UI interactions
Shared across features

✅ BasePage Layer
Reusable methods for:

Navigation
Click / Type / Wait
Dropdown handling
Alerts / Frames / Windows
Retry logic


🚨 Failure Handling
On test failure:

Screenshot captured
Trace collected (enabled only on failure ✅)
Logs attached to reports


🎯 Key Advantages
✔ Clear separation of concerns
✔ High reusability (shared pages)
✔ Clean and simple structure
✔ Easy onboarding for new team members
✔ Scalable for enterprise applications

🧪 Real-Time Example
🔹 End-to-End Flow
Login → Select Product → Add to Cart → Checkout

Uses:
LoginPage.cs
ProductPage.cs
CartPage.cs

✅ Demonstrates reusable Page Object Model

💡 Best Practice Highlight

🔥 “Features represent business behavior, Pages represent UI structure”


👨‍💻 Author
Valliyappan R V (Valli)
Lead Consultant - QA