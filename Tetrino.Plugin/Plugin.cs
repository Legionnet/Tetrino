using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace Tetrino.Plugin;

public sealed class Plugin : IDalamudPlugin
{
    public string Name => "Tetrino Plugin";

    private readonly IPluginLog pluginLog;

    public Plugin(IPluginLog pluginLog)
    {
        this.pluginLog = pluginLog;
        this.pluginLog.Information("Tetrino Plugin initialized.");
    }

    public void Dispose()
    {
        pluginLog.Information("Tetrino Plugin disposed.");
    }
}
