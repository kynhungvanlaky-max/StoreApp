using System.Net;

namespace Frontend.HttpHandlers;

public class RenderColdStartRetryHandler : DelegatingHandler
{
    private readonly ILogger<RenderColdStartRetryHandler> _logger;

    public RenderColdStartRetryHandler(ILogger<RenderColdStartRetryHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        const int maxRetries = 4;
        byte[]? contentBytes = null;
        if (request.Content != null)
        {
            contentBytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            HttpRequestMessage currentRequest = attempt == 1 ? request : CloneRequest(request, contentBytes);

            try
            {
                var response = await base.SendAsync(currentRequest, cancellationToken);

                // If successful or normal client response (2xx, 3xx, 4xx), return immediately
                if ((int)response.StatusCode < 500)
                {
                    return response;
                }

                // If 502 Bad Gateway, 503 Service Unavailable, 504 Gateway Timeout (Render cold-start indicators)
                if (response.StatusCode == HttpStatusCode.BadGateway ||
                    response.StatusCode == HttpStatusCode.ServiceUnavailable ||
                    response.StatusCode == HttpStatusCode.GatewayTimeout)
                {
                    if (attempt < maxRetries)
                    {
                        var delayMs = attempt * 2000;
                        _logger.LogWarning("[COLD-START RETRY] API returned {StatusCode} (attempt {Attempt}/{MaxRetries}). Waiting {Delay}ms for API container to wake up...",
                            response.StatusCode, attempt, maxRetries, delayMs);
                        response.Dispose();
                        await Task.Delay(delayMs, cancellationToken);
                        continue;
                    }
                }

                return response;
            }
            catch (HttpRequestException ex) when (attempt < maxRetries && !cancellationToken.IsCancellationRequested)
            {
                var delayMs = attempt * 2000;
                _logger.LogWarning(ex, "[COLD-START RETRY] Network connection to API failed (attempt {Attempt}/{MaxRetries}). Waiting {Delay}ms for container boot...",
                    attempt, maxRetries, delayMs);
                await Task.Delay(delayMs, cancellationToken);
            }
        }

        return await base.SendAsync(CloneRequest(request, contentBytes), cancellationToken);
    }

    private static HttpRequestMessage CloneRequest(HttpRequestMessage request, byte[]? contentBytes)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version
        };

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (contentBytes != null && request.Content != null)
        {
            clone.Content = new ByteArrayContent(contentBytes);
            foreach (var header in request.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return clone;
    }
}
