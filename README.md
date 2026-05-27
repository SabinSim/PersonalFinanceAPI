# 💰 Personal Finance API

A RESTful API for personal finance management built with **ASP.NET Core** and **Entity Framework Core**.

## 🛠️ Tech Stack

- **ASP.NET Core 8.0** — Web API framework
- **Entity Framework Core** — ORM
- **SQLite** — Database
- **Swagger / OpenAPI** — API documentation & testing

## 📌 Features

### CRUD
- **Categories** — Create and manage income/expense categories
- **Transactions** — Record income and expense transactions with date and category filtering
- **Budgets** — Set monthly budget limits per category (duplicate prevention enforced)

### Statistics API
| Endpoint | Description |
|----------|-------------|
| `GET /api/statistics/summary` | Monthly total income, expense, and net amount |
| `GET /api/statistics/by-category` | Expense breakdown by category with percentage |
| `GET /api/statistics/budget-vs-actual` | Budget vs actual spending with overage detection |
| `GET /api/statistics/trend` | 12-month income/expense trend for a given year |
| `GET /api/statistics/top-expenses` | Top N expenses by amount for a given month |

## 🗂️ Project Structure

```
PersonalFinanceAPI/
├── Controllers/
│   ├── CategoriesController.cs
│   ├── TransactionsController.cs
│   ├── BudgetsController.cs
│   └── StatisticsController.cs
├── DTOs/
│   ├── CategoryDto.cs
│   ├── TransactionDto.cs
│   ├── BudgetDto.cs
│   └── StatisticsDto.cs
├── Models/
│   ├── Category.cs
│   ├── Transaction.cs
│   └── Budget.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
└── Program.cs
```

## 🗄️ Database Schema

```
Category ──< Transaction
Category ──< Budget
```

- `Category` — Id, Name, Type (Income/Expense), Icon
- `Transaction` — Id, CategoryId (FK), Amount, Description, Date, Type
- `Budget` — Id, CategoryId (FK), LimitAmount, Month, Year
  - Unique constraint on (CategoryId, Month, Year)

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- JetBrains Rider or Visual Studio

### Run Locally

```bash
# Clone the repository
git clone https://github.com/SabinSim/PersonalFinanceAPI.git
cd PersonalFinanceAPI

# Apply database migrations
dotnet ef database update

# Run the application
dotnet run --project PersonalFinanceAPI
```

Open your browser and navigate to:
```
https://localhost:{port}/swagger
```

## 📡 API Endpoints

### Categories
```
GET    /api/categories
POST   /api/categories
PUT    /api/categories/{id}
DELETE /api/categories/{id}
```

### Transactions
```
GET    /api/transactions?type=Expense&categoryId=1&year=2026&month=5
GET    /api/transactions/{id}
POST   /api/transactions
PUT    /api/transactions/{id}
DELETE /api/transactions/{id}
```

### Budgets
```
GET    /api/budgets?year=2026&month=5
POST   /api/budgets
PUT    /api/budgets/{id}
DELETE /api/budgets/{id}
```

### Statistics
```
GET /api/statistics/summary?year=2026&month=5
GET /api/statistics/by-category?year=2026&month=5
GET /api/statistics/budget-vs-actual?year=2026&month=5
GET /api/statistics/trend?year=2026
GET /api/statistics/top-expenses?year=2026&month=5&count=5
```

## 📝 Example Requests

### Create a Category
```json
POST /api/categories
{
  "name": "식비",
  "type": "Expense",
  "icon": "🍔"
}
```

### Add a Transaction
```json
POST /api/transactions
{
  "categoryId": 1,
  "amount": 15000,
  "description": "점심 식사",
  "date": "2026-05-27T12:00:00",
  "type": "Expense"
}
```

### Set a Monthly Budget
```json
POST /api/budgets
{
  "categoryId": 1,
  "limitAmount": 300000,
  "month": 5,
  "year": 2026
}
```

## 📚 Course Context

Built as a portfolio project during the **Microsoft Back-End Developer** professional certificate on Coursera, applying skills from:
- Back-End Development with .NET (Course 3)
- Database Integration and Management (Course 4)
