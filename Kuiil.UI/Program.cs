using Kuiil.UI.Components;
using Kuiil.UI.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.Qdrant;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var ollamaUrl = builder.Configuration["OLLAMA_URL"] ?? throw new Exception("OLLAMA_URL is not set");
var chatModel = builder.Configuration["CHAT_MODEL"] ?? "llama3.1:8b";
var embeddingModel = builder.Configuration["EMBEDDING_MODEL"] ?? "nomic-embed-text:latest";
var booksApiUrl = builder.Configuration["BOOKS_API_URL"] ?? throw new Exception("BOOKS_API_URL is not set");

builder.Services.AddChatClient(new OllamaApiClient(ollamaUrl, chatModel))
    .UseFunctionInvocation()
    .UseOpenTelemetry(configure: c => c.EnableSensitiveData = builder.Environment.IsDevelopment());
builder.Services.AddEmbeddingGenerator(new OllamaApiClient(ollamaUrl, embeddingModel));

builder.AddQdrantClient("vectordb");
builder.Services.AddSingleton<IVectorStore, QdrantVectorStore>();

builder.Services.AddHttpClient<BooksHttpClient>(client => client.BaseAddress = new Uri(booksApiUrl));

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
