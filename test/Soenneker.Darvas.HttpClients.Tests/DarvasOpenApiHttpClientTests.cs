using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Soenneker.Darvas.HttpClients.Tests;

public sealed class DarvasOpenApiHttpClientTests
{
    [Test]
    public async Task RestrictsCredentialToConfiguredOrigin()
    {
        var origin = new Uri("https://api.darvas.app/v1");
        var capture = new CaptureHandler();
        using var client = new HttpClient(new DarvasAuthenticationHandler(origin, "test-key") { InnerHandler = capture }) { BaseAddress = origin };
        using HttpResponseMessage response = await client.GetAsync("/test");
        await Assert.That(capture.Authorization).IsEqualTo("test-key");
        await Assert.That(() => client.GetAsync("https://example.org/test")).Throws<InvalidOperationException>();
    }
}


