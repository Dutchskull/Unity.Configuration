using Microsoft.Extensions.Configuration;

public static class ConfigsLoader
{
    public static IConfigurationRoot BuildConfig(ConfigsAsset asset, string[] commandLineArgs = null)
        => ConfigSourceRegistry.Build(asset, commandLineArgs);

    public static void LoadAndApply(ConfigsAsset asset, string[] commandLineArgs = null)
    {
        IConfigurationRoot config = BuildConfig(asset, commandLineArgs);
        ConfigProvider.ReplaceConfiguration(config);
    }
}

