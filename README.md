# ECommerceAppSolution

A layered ASP.NET Core Web API catalog demo based on the six supplied sessions. It includes a generic repository, Unit of Work, Result pattern, product service, seeded SQL Server catalog, product image URL resolver, and API examples.

## Projects

- `ECommerce.API` — HTTP endpoints and static product images.
- `ECommerce.Application` — DTOs, service contract, Result pattern, AutoMapper profile, and picture URL resolver.
- `ECommerce.Domain` — catalog entities and repository contracts.
- `ECommerce.InfraStructure` — EF Core SQL Server context, generic repository, Unit of Work, and catalog seeding.

## Requirements

- Visual Studio 2022 with the ASP.NET and web development workload, or .NET 9 SDK.
- SQL Server LocalDB (included with common Visual Studio installations).
- Swagger UI is available at `/swagger` while the API is running.

## Run

1. Open `ECommerceAppSolution.sln` in Visual Studio. The `.slnx` file is also included.
2. Set `ECommerce.API` as the startup project and run it with the `https` profile.
3. On first startup, the API creates the `ECommerceStore` database and reads 6 brands, 4 product types, and 13 products from JSON seed files.
4. Product photos are served from `ECommerce.API/wwwroot/images/products`.

The default connection string uses `(localdb)\MSSQLLocalDB`. Change `ConnectionStrings:StoreDbContext` in `ECommerce.API/appsettings.json` if your SQL Server instance uses another name.

## Endpoints

- `GET /api/products` — list the seeded catalog.
- `GET /api/products/{id}` — get one product; an unknown ID returns 404.
- `GET /api/products/brands` — list product brands.
- `GET /api/products/types` — list product types.
- `GET /images/products/{filename}` — serve a product photo.
The `.http` file in the API project contains ready-to-send example requests for Visual Studio and compatible HTTP clients. Swagger UI is available at `/swagger`.

## GitHub

Initialize Git in this folder, create the first commit, then add your private GitHub repository as `origin` and push the branch you want to share. The root `.gitignore` excludes build output, IDE state, local databases, and secrets.
