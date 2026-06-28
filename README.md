# QuickSearch Admin Portal

A premium admin dashboard built with **ASP.NET Core MVC (.NET 10)** for managing products and users in the QuickSearch ecosystem. It communicates with the [QuickSearch API](../../Repos/QuickSearch-Elasticsearch-Product-Search-Engine-API/README.md) backend over HTTP.

---

## Tech Stack

| Layer            | Technology                                         |
| ---------------- | -------------------------------------------------- |
| **Runtime**      | .NET 10 (ASP.NET Core MVC)                         |
| **UI**           | Razor Views, Bootstrap 5, Bootstrap Icons           |
| **Auth**         | Cookie Authentication (via API login)               |
| **HTTP Client**  | `HttpClient` with typed API client                  |
| **Backend API**  | QuickSearch API (`http://localhost:5094`)            |

---

## Solution Structure

```
QuickSearchAdminPortal.slnx
├── QuickSearchAdminPortal            # MVC Web App (Controllers, Views, wwwroot)
│   ├── Controllers/
│   │   ├── AccountController.cs      # Login / Logout with cookie auth
│   │   ├── ProductController.cs      # Product CRUD (Index, Edit, Delete)
│   │   └── UserController.cs         # User management (Index, Delete)
│   ├── Views/
│   │   ├── Account/                  # Login page
│   │   ├── Product/                  # Product catalog & edit views
│   │   ├── User/                     # User management view
│   │   └── Shared/                   # Layout, partial views
│   └── wwwroot/                      # Static assets (CSS, JS)
│
├── QuickSearchAdminPortal.ApiClient  # Typed HTTP client for API communication
│   ├── IQuickSearchApiClient.cs      # Interface
│   └── QuickSearchApiClient.cs       # Implementation
│
└── QuickSearchAdminPortal.Models     # Shared DTOs
    └── Models/
        ├── Request/
        │   └── LoginRequest.cs
        └── Response/
            ├── LoginResponse.cs
            ├── ProductResponse.cs
            ├── PagedResponse.cs
            └── UserResponse.cs
```

---

## Features

### 🔐 Authentication
- Cookie-based login via the QuickSearch API `/api/auth/login` endpoint
- SHA-256 password hashing on the API side
- Role-based access — only **Admin** users can log in

### 📦 Product Management
- **View** — Paginated product catalog with search, filter by category/brand, and sorting
- **Edit** — Update product name, price, brand, category, and rating
- **Delete** — Remove products with confirmation dialog (deletes from DB + Elasticsearch)

### 👥 User Management
- **View** — List all users with their roles (Admin / User badges)
- **Edit** — Update users details
- **Delete** — Remove users with cascade delete (roles & login logs)

---

## Pages

| Page                | Route                     | Description                              |
| ------------------- | ------------------------- | ---------------------------------------- |
| **Login**           | `/Account/Login`          | Admin login form                         |
| **Products Catalog**| `/Product`                | Paginated product list with search/filter|
| **Edit Product**    | `/Product/Edit/{id}`      | Edit product details form                |
| **User Management** | `/User`                   | List all users with role badges          |

---

## Architecture Flow

```
Browser (Admin User)
    │
    ▼
┌───────────────────────────────┐
│  QuickSearchAdminPortal (MVC) │  ← Razor Views + Controllers
└─────────────┬─────────────────┘
              │  HttpClient
              ▼
┌───────────────────────────────────┐
│  QuickSearchAdminPortal.ApiClient │  ← Typed API client
└─────────────┬─────────────────────┘
              │  HTTP requests
              ▼
┌───────────────────────────┐
│  QuickSearch API           │  ← http://localhost:5094
│  (ASP.NET Core Web API)    │
└───────────────────────────┘
```

---

## API Endpoints Consumed

| Method   | API Endpoint               | Used By                     |
| -------- | -------------------------- | --------------------------- |
| `POST`   | `/api/auth/login`          | AccountController (Login)   |
| `GET`    | `/api/products/all`        | ProductController (Index)   |
| `GET`    | `/api/products/{id}`       | ProductController (Edit)    |
| `PUT`    | `/api/products/{id}`       | ProductController (Edit)    |
| `DELETE` | `/api/products/{id}`       | ProductController (Delete)  |
| `GET`    | `/api/users`               | UserController (Index)      |
| `DELETE` | `/api/users/{id}`          | UserController (Delete)     |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **QuickSearch API** must be running at `http://localhost:5094`

### Run the Admin Portal

```bash
cd QuickSearchAdminPortal
dotnet run
```

The portal will be available at:
- **HTTP**: `http://localhost:5281`
- **HTTPS**: `https://localhost:7147`

### Configuration

API base URL is configured in `QuickSearchAdminPortal/Program.cs` via `HttpClient` registration:

```csharp
builder.Services.AddHttpClient<IQuickSearchApiClient, QuickSearchApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5094");
});
```

---

## Default Admin Credentials

| Field    | Value                |
| -------- | -------------------- |
| Username | `admin`              |
| Password | `admin123`           |

---

## Running Both Applications

1. **Start the API first:**
   ```bash
   cd "QuickSearch-Elasticsearch-Product-Search-Engine-API/QuickSearch"
   dotnet run --project QuickSearch.Web
   ```

2. **Then start the Admin Portal:**
   ```bash
   cd "quick-search-admin/QuickSearchAdminPortal"
   dotnet run
   ```

3. Open `https://localhost:7147` and log in with admin credentials.

---

## Design

- **Dark theme** with premium glassmorphism styling
- **Bootstrap 5** + **Bootstrap Icons** for responsive UI
- **Micro-animations** and hover effects for polished UX
- Confirmation dialogs on destructive actions (delete)

---

## License

This project is for educational and development purposes.
