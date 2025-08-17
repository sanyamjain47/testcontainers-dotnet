using System.Threading.Tasks;
using Temporalio.Client;
using Xunit;

namespace Testcontainers.Temporal.Tests;

public sealed class TemporalTests : IAsyncLifetime
{
    private readonly TemporalContainer _temporalContainer = new TemporalBuilder().Build();

    public Task InitializeAsync()
    {
        return _temporalContainer.StartAsync();
    }

    public Task DisposeAsync()
    {
        return _temporalContainer.DisposeAsync().AsTask();
    }

    [Fact]
    public async Task CheckHealth()
    {
        var client = await TemporalClient.ConnectAsync(new TemporalClientConnectOptions(_temporalContainer.GetConnectionString()));
        var result = await client.Connection.CheckHealthAsync();
        Assert.True(result);
    }

    [Fact]
    public void GetUiAddressReturnsUrl()
    {
        // When
        var uiAddress = _temporalContainer.GetUiAddress();

        // Then
        Assert.NotNull(uiAddress);
        Assert.StartsWith("http://", uiAddress);
    }
}