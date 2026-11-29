using Frontend.Components;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Configure Vietnamese culture for currency and numbers (e.g. 245.000 đ)
var viCulture = new System.Globalization.CultureInfo("vi-VN");
viCulture.NumberFormat.CurrencySymbol = "đ";
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = viCulture;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = viCulture;

// Configure DataProtection to use local folder with resilient fallback for container non-root users
var dataProtectionKeysPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection-Keys");
try
{
    Directory.CreateDirectory(dataProtectionKeysPath);
}
catch
{
    dataProtectionKeysPath = Path.Combine(Path.GetTempPath(), "NexusKeys-DataProtection-Keys");
    Directory.CreateDirectory(dataProtectionKeysPath);
}

// Ensure static persistent DataProtection key XML exists to prevent session and cart data loss on container restart/redeploy
try
{
    var masterKeyFile = Path.Combine(dataProtectionKeysPath, "key-f5719a4a-34c2-45a6-9c6e-0fc31763af6e.xml");
    if (!File.Exists(masterKeyFile))
    {
        const string masterKeyXml = """
            <?xml version="1.0" encoding="utf-8"?>
            <key id="f5719a4a-34c2-45a6-9c6e-0fc31763af6e" version="1">
              <creationDate>2026-10-18T05:57:04.0575957Z</creationDate>
              <activationDate>2026-10-18T05:57:04.0575957Z</activationDate>
              <expirationDate>2099-01-01T00:00:00.0000000Z</expirationDate>
              <descriptor deserializerType="Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel.AuthenticatedEncryptorDescriptorDeserializer, Microsoft.AspNetCore.DataProtection, Version=10.0.0.0, Culture=neutral, PublicKeyToken=adb9793829ddae60">
                <descriptor>
                  <encryption algorithm="AES_256_CBC" />
                  <validation algorithm="HMACSHA256" />
                  <masterKey p4:requiresEncryption="true" xmlns:p4="http://schemas.asp.net/2015/03/dataProtection">
                    <value>hrQr60zJ7OTx/bH2iOPIQVFhWESPCi72NFvOYKTIECTP+QP+m4XY4yr7mStWj3MmYJa3B2+EeemRhT5HLueK4w==</value>
                  </masterKey>
                </descriptor>
              </descriptor>
            </key>
            """;
        File.WriteAllText(masterKeyFile, masterKeyXml.Trim());
    }
}
catch { }

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
    .SetApplicationName("GameStore.Frontend");

builder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});


// Keep local/server logging portable and avoid requiring Windows Event Log privileges.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configure port dynamically with dual-stack IPv4+IPv6 binding (for Railway/Render/Cloud Run)
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://+:{port}");
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();

// Cold-start retry handler and Warmup/Keep-Alive services
builder.Services.AddTransient<Frontend.HttpHandlers.RenderColdStartRetryHandler>();

// HttpClient -> API
builder.Services.AddHttpClient("API", client => {
    var rawUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? builder.Configuration["ApiSettings__BaseUrl"] ?? "https://nexuskeys-api-production.up.railway.app/";
    if (!rawUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !rawUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) {
        rawUrl = "https://" + rawUrl;
    }
    if (!rawUrl.EndsWith("/")) rawUrl += "/";
    client.BaseAddress = new Uri(rawUrl);
    client.Timeout = TimeSpan.FromSeconds(60);
}).AddHttpMessageHandler<Frontend.HttpHandlers.RenderColdStartRetryHandler>();

builder.Services.AddHttpClient("Warmup", client => {
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHostedService<Frontend.Services.RenderKeepAliveService>();

// Services & ViewModels will be registered here as they are created
builder.Services.AddScoped<Frontend.Services.ToastService>();
builder.Services.AddScoped<Frontend.Services.AuthService>();
builder.Services.AddScoped<Frontend.ViewModels.AuthViewModel>();
builder.Services.AddScoped<Frontend.Services.AuthorizedApiClient>();

builder.Services.AddScoped<Frontend.Services.ProductService>();
builder.Services.AddScoped<Frontend.Services.CategoryService>();
builder.Services.AddScoped<Frontend.ViewModels.ProductViewModel>();
builder.Services.AddScoped<Frontend.ViewModels.ProductDetailViewModel>();

builder.Services.AddScoped<Frontend.Services.AssistantService>();
builder.Services.AddScoped<Frontend.ViewModels.AssistantViewModel>();

builder.Services.AddScoped<Frontend.Services.OrderService>();
builder.Services.AddScoped<Frontend.ViewModels.CartViewModel>();
builder.Services.AddScoped<Frontend.ViewModels.CheckoutViewModel>();

builder.Services.AddScoped<Frontend.Services.UserService>();
builder.Services.AddScoped<Frontend.ViewModels.ProfileViewModel>();
builder.Services.AddScoped<Frontend.ViewModels.OrderViewModel>();

builder.Services.AddScoped<Frontend.Services.WishlistService>();
builder.Services.AddScoped<Frontend.ViewModels.WishlistViewModel>();

builder.Services.AddScoped<Frontend.Services.NewsService>();
builder.Services.AddScoped<Frontend.ViewModels.NewsViewModel>();

builder.Services.AddScoped<Frontend.Services.ReviewService>();
builder.Services.AddScoped<Frontend.Services.WalletService>();
builder.Services.AddScoped<Frontend.Services.SupportService>();
builder.Services.AddScoped<Frontend.Services.RecentlyViewedService>();
builder.Services.AddScoped<Frontend.Services.RecommendationService>();

var app = builder.Build();

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found");

app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { service = "nexuskeys-storefront", status = "healthy", timestamp = DateTime.UtcNow }));
app.MapGet("/healthz", () => Results.Ok(new { service = "nexuskeys-storefront", status = "healthy", timestamp = DateTime.UtcNow }));
app.MapGet("/health-storefront", (IConfiguration cfg) => { var apiBase = cfg["ApiSettings:BaseUrl"]; return Results.Ok(new { status = "healthy", apiBase }); });
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
