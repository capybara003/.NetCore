# .NET Core 8 GraphQL API with EF Core and PostgreSQL

A minimalist .NET Core 8 API with GraphQL endpoint using EF Core and PostgreSQL.

## Prerequisites

- .NET 8 SDK
- PostgreSQL (running locally or remotely)
- Your PostgreSQL connection details

## Setup Instructions

### 1. Install .NET 8 SDK

```bash
# Ubuntu/Debian
sudo apt install dotnet-sdk-8.0

# Or using snap
sudo snap install dotnet-sdk --classic
```

### 2. Configure PostgreSQL Connection

Update `appsettings.json` with your PostgreSQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=graphqlapi_db;Username=postgres;Password=your_password"
  }
}
```

### 3. Create the Database

```bash
# Connect to PostgreSQL and create the database
psql -U postgres
CREATE DATABASE graphqlapi_db;
\q
```

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Create and Apply Migration

```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

### 6. Run the Application

```bash
dotnet run
```

The API will be available at:
- GraphQL endpoint: `http://localhost:5000/graphql` (or `https://localhost:5001/graphql`)
- GraphQL Playground: `http://localhost:5000/graphql` (use Banana Cake Pop or GraphQL Playground)

## GraphQL Queries and Mutations

### Query Examples

**Get all products:**
```graphql
query {
  products {
    id
    name
    description
    price
    createdAt
  }
}
```

**Get product by ID:**
```graphql
query {
  productById(id: 1) {
    id
    name
    description
    price
  }
}
```

**Filtered query:**
```graphql
query {
  products(where: { price: { gt: 10.0 } }) {
    id
    name
    price
  }
}
```

### Mutation Examples

**Create a product:**
```graphql
mutation {
  createProduct(
    name: "Laptop"
    description: "High-performance laptop"
    price: 999.99
  ) {
    id
    name
    price
  }
}
```

**Update a product:**
```graphql
mutation {
  updateProduct(
    id: 1
    name: "Updated Laptop"
    price: 899.99
  ) {
    id
    name
    price
  }
}
```

**Delete a product:**
```graphql
mutation {
  deleteProduct(id: 1)
}
```

## Project Structure

```
GraphQLApi/
├── Data/
│   └── ApplicationDbContext.cs    # EF Core DbContext
├── Models/
│   └── Product.cs                  # Product entity model
├── GraphQL/
│   ├── Queries/
│   │   └── ProductQuery.cs        # GraphQL queries
│   └── Mutations/
│       └── ProductMutation.cs     # GraphQL mutations
├── Migrations/                     # EF Core migrations
├── Program.cs                      # Application entry point
├── appsettings.json               # Configuration
└── GraphQLApi.csproj              # Project file
```

## Technologies Used

- **.NET 8.0** - Latest .NET framework
- **HotChocolate** - GraphQL server for .NET
- **Entity Framework Core 8** - ORM
- **Npgsql** - PostgreSQL provider for EF Core
- **PostgreSQL** - Database

## Notes

- The application automatically runs migrations on startup (development mode)
- GraphQL endpoint supports filtering, sorting, and projections
- All timestamps are stored in UTC

