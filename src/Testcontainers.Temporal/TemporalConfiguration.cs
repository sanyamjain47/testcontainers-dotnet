namespace Testcontainers.Temporal;

/// <inheritdoc cref="ContainerConfiguration" />
public sealed class TemporalConfiguration : ContainerConfiguration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalConfiguration" /> class.
    /// </summary>
    public TemporalConfiguration()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalConfiguration" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    public TemporalConfiguration(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
        : base(resourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalConfiguration" /> class.
    /// </summary>
    /// <param name="dockerResourceConfiguration">The Docker resource configuration.</param>
    public TemporalConfiguration(IContainerConfiguration dockerResourceConfiguration)
        : base(dockerResourceConfiguration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalConfiguration" /> class.
    /// </summary>
    /// <param name="oldValue">The old Docker resource configuration.</param>
    /// <param name="newValue">The new Docker resource configuration.</param>
    public TemporalConfiguration(TemporalConfiguration oldValue, TemporalConfiguration newValue)
        : base(oldValue, newValue)
    {
    }
}
