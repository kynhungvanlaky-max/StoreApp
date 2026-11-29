using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Frontend.Services;

public class RenderKeepAliveService : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RenderKeepAliveService> _logger;

    public RenderKeepAliveService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<RenderKeepAliveService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. Initial warm-up ping immediately after startup to spin up sleeping API and Admin
        try
        {
            await Task.Delay(1500, stoppingToken);
            await WarmupAllAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            _logger.LogDebug("[KEEP-ALIVE] Initial warmup note: {Message}", ex.Message);
        }

        // 2. Periodic keep-alive ping every 9 minutes (Render free tier sleeps after 15 minutes of inactivity)
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(9));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    await WarmupAllAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogDebug("[KEEP-ALIVE] Periodic timer tick error: {Message}", ex.Message);
            }
        }
    }

    private async Task WarmupAllAsync(CancellationToken cancellationToken)
    {
        var isLocal = string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase);

        var apiBase = _configuration["ApiSettings:BaseUrl"] ?? "https://nexuskeys-api-production.up.railway.app/";
        var adminBase = _configuration["AdminPortal:BaseUrl"] ?? "https://nexuskeys-admin-production.up.railway.app/";
        const string storefrontBase = "https://nexuskeys-storefront-production.up.railway.app/";

        if (isLocal && apiBase.Contains("localhost"))
        {
            // Do not keep alive localhost in development
            return;
        }

        var targets = new[]
        {
            $"{apiBase.TrimEnd('/')}/health",
            $"{adminBase.TrimEnd('/')}/health",
            $"{storefrontBase.TrimEnd('/')}/health"
        };

        var client = _httpClientFactory.CreateClient("Warmup");

        foreach (var url in targets)
        {
            if (cancellationToken.IsCancellationRequested) break;
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(15));
                using var response = await client.GetAsync(url, cts.Token);
                _logger.LogInformation("[KEEP-ALIVE] Ping {Url} -> {StatusCode}", url, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogDebug("[KEEP-ALIVE] Ping {Url} note: {Message}", url, ex.Message);
            }
        }
    }
}
