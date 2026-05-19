# 🏦 Core Banking System

A simplified banking system built using **C# and .NET**, designed to demonstrate real-world application of **Clean Architecture**, **OOP**, and layered system design.

---

## 📌 Overview

This project simulates core banking operations such as:

* Customer management
* Account creation and handling
* Deposits, withdrawals, and transfers

The system focuses on **separation of concerns**, **scalability**, and **maintainability**.

---

## 🧱 Architecture

The project follows **Clean Architecture** with clearly separated layers:

* **Domain** → Core business logic and entities
* **Application** → Use cases and services
* **Infrastructure** → Data access (In-Memory )
* **API** → Controllers / Interaction layer
* **Root** → Entry point & dependency injection

---

## ⚙️ Core Features

### 👤 Customer Management

* Add new customers
* Retrieve customer by ID
* List all customers
* Delete customers

### 💳 Account Management

* Open Savings / Current accounts
* Deposit money
* Withdraw money
* Freeze / Close account
* Check balance

### 🔄 Transactions

* Transfer money between accounts
* Full validation (balance, account status, existence)
* View transaction history

---

## 🧠 Business Rules

### Savings Account

* 3% monthly interest
* Max 3 withdrawals per month

### Current Account

* Unlimited withdrawals
* Overdraft up to 500 EGP

---

## 🧩 OOP Concepts Used

* **Abstraction** → Base `Account` class
* **Inheritance** → Account types
* **Polymorphism** → Different withdrawal logic
* **Encapsulation** → Controlled balance updates

---

## 🛠️ Tech Stack

* C#
* .NET
* Clean Architecture
* In-Memory Database (FakeDatabase)
* Git & GitHub

---

## 🚀 Future Improvements

* Replace FakeDatabase with PostgreSQL
* Implement Entity Framework Core
* Add Unit Testing (xUnit)
* Convert to ASP.NET Core Web API
* Add JWT Authentication

---

## 📂 Project Structure

```
CoreBankingSystem/
├── src/
│   ├── Domain/
│   │   ├── Accounts/
│   │   ├── Customers/
│   │   ├── Transactions/
│   │   └── Enums/
│   ├── Infrastructure/
│   │   ├── DataBase/
│   │   └── Repositories/
│   ├── Application/
│   │   └── Service/
│   ├── API/
│   │   └── Controllers/
│   └── Root/
├── CoreBankingSystem.slnx
├── README.md
└── .gitignore
```

---

## 🧪 Running the Project

1. Clone the repository
2. Open in VS Code or Visual Studio
3. Run the project

---

## 📌 Notes

This project is built for learning and demonstrating backend architecture and system design principles.

---

## ⭐ If you like the project

Give it a star ⭐ and feel free to contribute!
