
# 📦 Stocks Management API (.NET Core)

This project is a backend API built using **ASP.NET Core**, **Entity Framework Core**, and **JWT Authentication**. It supports stock operations such as adding, updating, deleting, and retrieving stock items, along with secure user authentication (Register & Login) using **ASP.NET Core Identity** and JWT.

---

## 🚀 Features

- ✅ User Registration & Login
- 🔐 JWT-based Authentication
- 📄 Entity Framework Core for DB access
- 🔁 CRUD operations on Stocks
- 📦 Clean API Structure with Controllers, Repositories, DTOs
- 📃 Swagger API Documentation

---

## 🛠️ Tech Stack

- **Backend**: ASP.NET Core Web API
- **Authentication**: ASP.NET Core Identity + JWT
- **ORM**: Entity Framework Core
- **Database**: SQL Server / LocalDB
- **API Testing**: Swagger (Swashbuckle)

---

## 📂 Project Structure

```
api/
├── Controllers/
│   ├── AuthController.cs
│   └── StockController.cs
├── Interfaces/
│   └── IStockRepository.cs
├── Models/
│   ├── ApplicationUser.cs
│   └── Stock.cs
├── DTOs/
│   ├── LoginModel.cs
│   └── RegisterModel.cs
├── Repositories/
│   └── StockRepository.cs
├── Data/
│   └── ApplicationDBContext.cs
├── Program.cs
└── appsettings.json
```

---

## 🔧 Setup Instructions

### 1. Clone the repository

```bash
git clone https://github.com/yourusername/stocks-api.git
cd stocks-api
```

### 2. Update Database

```bash
dotnet ef database update
```

Make sure your connection string is set correctly in `appsettings.json`.

### 3. Run the Application

```bash
dotnet run
```

Navigate to `https://localhost:PORT/swagger` to test the API via Swagger UI.

---

## 🔐 Authentication Workflow

- **Register**: `POST /api/auth/register`
- **Login**: `POST /api/auth/login` → Returns JWT Token

Add the token in Swagger:
```
Authorization: Bearer <your-token>
```

---

## 📮 Stocks Endpoints (with Auth)

| Method | Endpoint             | Description         |
|--------|----------------------|---------------------|
| GET    | `/api/stock`         | List all stocks     |
| GET    | `/api/stock/{id}`    | Get stock by ID     |
| POST   | `/api/stock`         | Add new stock       |
| PUT    | `/api/stock/{id}`    | Update stock by ID  |
| DELETE | `/api/stock/{id}`    | Delete stock by ID  |

---

## 🧠 Author

**Kartik Raika**

> Passionate about backend development and building secure, scalable APIs.  
> Connect with me: [LinkedIn](https://linkedin.com) | [GitHub](https://github.com/yourusername)

---

## ⭐️ GitHub

If you find this project useful, consider giving it a ⭐️ on GitHub.
