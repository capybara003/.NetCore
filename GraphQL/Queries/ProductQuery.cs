using GraphQLApi.Data;
using GraphQLApi.Models;
using HotChocolate;
using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;

namespace GraphQLApi.GraphQL.Queries;

[ExtendObjectType("Query")]
public class ProductQuery
{
    [UseDbContext(typeof(ApplicationDbContext))]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Product> GetProducts([ScopedService] ApplicationDbContext context)
    {
        return context.Products;
    }

    [UseDbContext(typeof(ApplicationDbContext))]
    public async Task<Product?> GetProductById(
        int id,
        [ScopedService] ApplicationDbContext context)
    {
        return await context.Products.FirstOrDefaultAsync(p => p.Id == id);
    }
}

