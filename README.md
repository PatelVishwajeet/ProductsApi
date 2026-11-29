# ProductsApi

An ASP.NET Core Web API (.NET 10) built with C# in Visual Studio implementing full CRUD operations (`GET`, `POST`, `PUT`, `DELETE`) on an in-memory product catalog.

## Project Structure

- `Models/Product.cs` — Product entity (`Id`, `Name`, `Price`, `Stock`).
- `Services/ProductService.cs` — Business logic and in-memory product storage (registered as a Singleton in `Program.cs`).
- `Controllers/ProductsController.cs` — REST API endpoints under `/api/products`.
- `Program.cs` — Application setup and dependency injection registration.
- `ProductsApi.http` — HTTP requests for testing endpoints in Visual Studio.

## Endpoints

| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get a product by ID |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products/{id}` | Update an existing product |
| `DELETE` | `/api/products/{id}` | Delete a product by ID |

## Running and Testing

1. Open `ProductsApi` in Visual Studio and press `F5` to run with HTTPS.
2. Open `ProductsApi.http` and click **Send request** on each request to test the endpoints.
