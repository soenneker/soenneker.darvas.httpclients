using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Darvas.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Darvas.
/// </summary>
public interface IDarvasOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared authenticated HTTP client for raw responses including pagination metadata.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
