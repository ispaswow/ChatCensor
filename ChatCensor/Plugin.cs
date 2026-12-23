using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Interface.Windowing;
using ChatCensor.Windows;

namespace ChatCensor;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInterop { get; private set; } = null!;
    [PluginService] internal static IAddonLifecycle AddonLifecycle { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;


    private const string CommandName = "/chatcensor";

    private readonly Configuration configuration;
    private readonly ChatInterceptor interceptor;
    private readonly WindowSystem windowSystem = new("ChatCensor");
    private readonly ConfigWindow configWindow;

    public Plugin()
    {
        this.configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        var filter = new ChatFilter(this.configuration);
        this.interceptor = new ChatInterceptor(filter, this.configuration);
        this.interceptor.Setup();

        this.configWindow = new ConfigWindow(this.configuration);
        this.windowSystem.AddWindow(this.configWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Chat Censor settings. Use \"/chatcensor on\" or \"/chatcensor off\" to toggle filtering.",
        });

        PluginInterface.UiBuilder.Draw += DrawUi;
        PluginInterface.UiBuilder.OpenConfigUi += OpenConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += OpenConfigUi;
    }

    private void OnCommand(string command, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "on":
                this.configuration.Enabled = true;
                this.configuration.Save();
                ChatGui.Print("[ChatCensor] Filtering enabled.");
                break;
            case "off":
                this.configuration.Enabled = false;
                this.configuration.Save();
                ChatGui.Print("[ChatCensor] Filtering disabled.");
                break;
            default:
                this.configWindow.Toggle();
                break;
        }
    }

    private void DrawUi() => this.windowSystem.Draw();

    private void OpenConfigUi() => this.configWindow.Toggle();

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= DrawUi;
        PluginInterface.UiBuilder.OpenConfigUi -= OpenConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= OpenConfigUi;

        CommandManager.RemoveHandler(CommandName);
        this.windowSystem.RemoveAllWindows();
        this.configWindow.Dispose();
        this.interceptor.Dispose();
    }
}
