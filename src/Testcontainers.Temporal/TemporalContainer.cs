namespace Testcontainers.Temporal;

/// <inheritdoc cref="DockerContainer" />
[PublicAPI]
public sealed class TemporalContainer : DockerContainer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalContainer" /> class.
    /// </summary>
    /// <param name="configuration">The container configuration.</param>
    public TemporalContainer(TemporalConfiguration configuration)
        : base(configuration)
    {
    }

    /// <summary>
    /// Gets the Temporal connection string.
    /// </summary>
    /// <returns>The Temporal connection string.</returns>
    public string GetConnectionString()
    {
        return $"{Hostname}:{GetMappedPublicPort(TemporalBuilder.TemporalPort)}";
    }

    /// <summary>
    /// Gets the Temporal UI address.
    /// </summary>
    /// <returns>The Temporal UI address.</returns>
    public string GetUiAddress()
    {
        return $"http://{Hostname}:{GetMappedPublicPort(TemporalBuilder.TemporalUiPort)}";
    }
}