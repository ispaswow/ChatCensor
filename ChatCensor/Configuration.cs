using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace ChatCensor;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    /// <summary>Master on/off switch for all filtering.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Print a local-only notice to yourself when a message is blocked.</summary>
    public bool ShowBlockNotice { get; set; } = true;

    public List<CensorRule> Rules { get; set; } = new();

    public void Save()
        => Plugin.PluginInterface.SavePluginConfig(this);
}
