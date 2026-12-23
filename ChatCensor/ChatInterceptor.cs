using System;
using System.Text;
using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.Shell;

namespace ChatCensor;

public sealed unsafe class ChatInterceptor : IDisposable
{
    private delegate int ExecuteCommandInnerDelegate(ShellCommandModule* module, Utf8String* message, UIModule* uiModule);

    private Hook<ExecuteCommandInnerDelegate>? hook;

    private readonly ChatFilter filter;
    private readonly Configuration config;

    public ChatInterceptor(ChatFilter filter, Configuration config)
    {
        this.filter = filter;
        this.config = config;
    }

    public void Setup()
    {
        try
        {
            // Fallback if this member name ever changes:
            //   var address = (nint)ShellCommandModule.Addresses.ExecuteCommandInner.Value;
            var address = (nint)ShellCommandModule.MemberFunctionPointers.ExecuteCommandInner;
            Plugin.Log.Information($"[ChatCensor] resolved ExecuteCommandInner = 0x{address:X}");
            if (address == 0)
            {
                Plugin.Log.Error("ChatCensor: ExecuteCommandInner address was null; filtering disabled.");
                return;
            }

            this.hook = Plugin.GameInterop.HookFromAddress<ExecuteCommandInnerDelegate>(address, this.ExecuteCommandInnerDetour);
            this.hook.Enable();
            Plugin.Log.Information("[ChatCensor] chat interception hook enabled.");
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "ChatCensor: failed to set up the chat interception hook.");
        }
    }

    private int ExecuteCommandInnerDetour(ShellCommandModule* module, Utf8String* message, UIModule* uiModule)
    {
        try
        {
            if (this.config.Enabled && message != null)
            {
                var text = message->ToString();
                if (!string.IsNullOrEmpty(text))
                {
                    var result = this.filter.Apply(text);
                    Plugin.Log.Information($"[ChatCensor] intercept: text='{text}' outcome={result.Outcome}");

                    switch (result.Outcome)
                    {
                        case FilterOutcome.Block:
                            if (this.config.ShowBlockNotice)
                                Plugin.ChatGui.PrintError($"[ChatCensor] Message blocked (matched \"{result.MatchedWord}\").");
                            return 0;

                        case FilterOutcome.Replace:
                            if (string.IsNullOrEmpty(result.Text))
                            {
                                if (this.config.ShowBlockNotice)
                                    Plugin.ChatGui.PrintError("[ChatCensor] Message blocked (empty after censoring).");
                                return 0;
                            }
                            SetMessage(message, result.Text);
                            break;

                        case FilterOutcome.Pass:
                        default:
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "ChatCensor: error while filtering an outgoing message.");
        }

        return this.hook!.Original(module, message, uiModule);
    }

    private static void SetMessage(Utf8String* message, string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var buffer = new byte[bytes.Length + 1];
        Array.Copy(bytes, buffer, bytes.Length);
        fixed (byte* p = buffer)
        {
            message->SetString(p);
        }
    }

    public void Dispose()
    {
        this.hook?.Disable();
        this.hook?.Dispose();
    }
}
