namespace Testcontainers.Temporal;

/// <inheritdoc cref="ContainerBuilder{TBuilderEntity, TContainerEntity, TConfigurationEntity}" />
[PublicAPI]
public sealed class TemporalBuilder : ContainerBuilder<TemporalBuilder, TemporalContainer, TemporalConfiguration>
{
    public const string TemporalImage = "temporalio/temporal:1.4.1";

    public const ushort TemporalPort = 7233;

    public const ushort TemporalUiPort = 8233;

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalBuilder" /> class.
    /// </summary>
    public TemporalBuilder()
        : this(new TemporalConfiguration())
    {
        DockerResourceConfiguration = Init().DockerResourceConfiguration;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TemporalBuilder" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    private TemporalBuilder(TemporalConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    /// <inheritdoc />
    protected override TemporalConfiguration DockerResourceConfiguration { get; }

    /// <inheritdoc />
    public override TemporalContainer Build()
    {
        Validate();
        return new TemporalContainer(DockerResourceConfiguration);
    }

    /// <inheritdoc />
    protected override TemporalBuilder Init()
    {
        return base.Init()
            .WithImage(TemporalImage)
            .WithPortBinding(TemporalPort, true)
            .WithPortBinding(TemporalUiPort, true)
            .WithCommand("server", "start-dev", "--ip", "0.0.0.0")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("UI:      http://0.0.0.0:8233"));
    }

    /// <inheritdoc />
    protected override TemporalBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new TemporalConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override TemporalBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new TemporalConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override TemporalBuilder Merge(TemporalConfiguration oldValue, TemporalConfiguration newValue)
    {
        return new TemporalBuilder(new TemporalConfiguration(oldValue, newValue));
    }
}
