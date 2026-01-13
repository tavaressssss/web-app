using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using web_app.Components;
using webapp;
using web_app.Auth;

var builder = WebApplication.CreateBuilder(args);

// Adicionar serviços ao contentor.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// --- CORREÇÃO AQUI ---
// Configura o limite do SignalR separadamente para permitir uploads maiores (10MB)
builder.Services.AddSignalR(hubOptions =>
{
    hubOptions.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10MB
    hubOptions.ClientTimeoutInterval = TimeSpan.FromMinutes(2);
});

// --- 1. AUTENTICAÇÃO ---
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, SimpleAuthStateProvider>();

// --- 2. STORAGE (PDFs) ---
var storageString = builder.Configuration.GetConnectionString("AzureStorage");
if (!string.IsNullOrEmpty(storageString))
{
    builder.Services.AddSingleton(x => new BlobServiceClient(storageString));
}

// --- 3. BASE DE DADOS (SQL) ---
var sqlString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(sqlString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
    }));

// ------------------------------

var app = builder.Build();

// Configurar o pipeline HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();