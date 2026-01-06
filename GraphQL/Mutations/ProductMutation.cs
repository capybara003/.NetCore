using GraphQLApi.Data;
using GraphQLApi.Models;
using HotChocolate;
using Microsoft.EntityFrameworkCore;

namespace GraphQLApi.GraphQL.Mutations;

[ExtendObjectType("Mutation")]
public class ProductMutation
{
    [UseDbContext(typeof(ApplicationDbContext))]
    public async Task<Product> CreateProduct(
        string name,
        string description,
        decimal price,
        [ScopedService] ApplicationDbContext context)
    {
        var product = new Product
        {
            Name = name,
            Description = description,
            Price = price,
            CreatedAt = DateTime.UtcNow
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return product;
    }

    [UseDbContext(typeof(ApplicationDbContext))]
    public async Task<Product?> UpdateProduct(
        int id,
        string? name,
        string? description,
        decimal? price,
        [ScopedService] ApplicationDbContext context)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        
        if (product == null)
            return null;

        if (name != null)
            product.Name = name;
        if (description != null)
            product.Description = description;
        if (price.HasValue)
            product.Price = price.Value;

        await context.SaveChangesAsync();
        return product;
    }

    [UseDbContext(typeof(ApplicationDbContext))]
    public async Task<bool> DeleteProduct(
        int id,
        [ScopedService] ApplicationDbContext context)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        
        if (product == null)
            return false;

        context.Products.Remove(product);
        await context.SaveChangesAsync();
        return true;
    }
}

