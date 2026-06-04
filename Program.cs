using Demo05.Data;
using Demo05.Models;
using Demo05.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.Embeddings;
using OllamaSharp;
using Pgvector;
using Pgvector.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var cnnStr = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(cnnStr, p => p.UseVector()));

builder.Services.AddTransient<OllamaApiClient>(x => new OllamaApiClient(
    uriString: "http://localhost:11434",
    defaultModel: "mxbai-embed-large"));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("v1/seed", async (AppDbContext context, OllamaApiClient ollama) =>
{
    var products = await context.Products.AsNoTracking().ToListAsync();

    foreach (var product in products)
    {
        var service = ollama.AsTextEmbeddingGenerationService();
        var embeddings = await service.GenerateEmbeddingAsync(product.Category);

        var recomendation = new Recomendation
        {
            Title = product.Title,
            Category = product.Category,
            Embedding = new Vector(embeddings)
        };

        await context.Recomendations.AddAsync(recomendation);
        await context.SaveChangesAsync();
    }

    return Results.Ok(new { message = "OK" });
});

app.MapPost("v1/products", async (
    CreateProductViewModel model, AppDbContext context, OllamaApiClient ollama) =>
{
    var product = new Product
    {
        Id = 16,
        Title = model.Title,
        Category = model.Category,
        Summary = model.Summary,
        Description = model.Description
    };

    await context.Products.AddAsync(product);

    var service = ollama.AsTextEmbeddingGenerationService();
    var embedding = await service.GenerateEmbeddingAsync(product.Category);

    var recomendation = new Recomendation
    {
        Title = product.Title,
        Category = product.Category,
        Embedding = new Vector(embedding)
    };

    await context.Recomendations.AddAsync(recomendation);
    await context.SaveChangesAsync();

    return Results.Created();
});

app.MapPost("v1/prompt", async (QuestionViewModel model, AppDbContext context, OllamaApiClient ollama) =>
{
    var service = ollama.AsTextEmbeddingGenerationService();
    var embedding = await service.GenerateEmbeddingAsync(model.prompt);

    var recomendations = await context.Recomendations
        .AsNoTracking()
        .OrderBy(x => x.Embedding.CosineDistance(new Vector(embedding.ToArray())))
        .Take(3)
        .Select(x=> new
        {
            x.Title,
            x.Category           
        })
        .ToListAsync();

    return Results.Ok(recomendations);

});

app.Run();
