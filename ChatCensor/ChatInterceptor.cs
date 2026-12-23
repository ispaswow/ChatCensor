using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace ChatCensor;

public sealed class ChatInterceptor : IDisposable
{
    private delegate void ProcessChatBoxDelegate(IntPtr uiModule, IntPtr message, IntPtr unused, byte a4);

    private Hook<ProcessChatBoxDelegate>? hook;

    private readonly ChatFilter filter;
    private readonly Configuration config;

    private const int MaxMessageBytes = 500;

    public ChatInterceptor(ChatFilter filter, Configuration config)
    {
        this.filter = filter;
        this.config = config;
    }

    public unsafe void Setup()
    {
        try
        {
            // Address resolved by FFXIVClientStructs (patch-stable, no signature to maintain).
            // Fallback if this member name ever changes:
            //   var address = (nint)UIModule.Addresses.ProcessChatBoxEntry.Value;
            var address = (nint)UIModule.MemberFunctionPointers.ProcessChatBoxEntry;
            if (address == 0)
            {
                Plugin.Log.Error("ChatCensor: ProcessChatBoxEntry address was null; filtering disabled.");
                return;
            }

            this.hook = Plugin.GameInterop.HookFromAddress<ProcessChatBoxDelegate>(address, this.ProcessChatBoxDetour);
            this.hook.Enable();
            Plugin.Log.Information("ChatCensor: chat interception hook enabled.");
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "ChatCensor: failed to set up the chat interception hook.");
        }
    }

    private void ProcessChatBoxDetour(IntPtr uiModule, IntPtr message, IntPtr unused, byte a4)
    {
        try
        {
            if (this.config.Enabled && message != IntPtr.Zero)
            {
                var text = ReadMessage(message);
                if (!string.IsNullOrEmpty(text))
                {
                    var result = this.filter.Apply(text);
                    switch (result.Outcome)
                    {
                        case FilterOutcome.Block:
                            if (this.config.ShowBlockNotice)
                            {
                                Plugin.ChatGui.PrintError(
                                    $"[ChatCensor] Message blocked (matched \"{result.MatchedWord}\").");
                            }
                            return;

                        case FilterOutcome.Replace:
                            var byteLen = Encoding.UTF8.GetByteCount(result.Text);
                            if (byteLen == 0)
                            {
                                if (this.config.ShowBlockNotice)
                                    Plugin.ChatGui.PrintError("[ChatCensor] Message blocked (empty after censoring).");
                                return;
                            }

                            if (byteLen <= MaxMessageBytes)
                            {
                                SendModified(uiModule, result.Text, a4);
                                return;
                            }

                            Plugin.Log.Warning(
                                "ChatCensor: censored message exceeded the length limit; sending it unmodified.");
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

        this.hook!.Original(uiModule, message, unused, a4);
    }

    private static string ReadMessage(IntPtr message)
    {
        var textPtr = Marshal.ReadIntPtr(message, 0);
        if (textPtr == IntPtr.Zero)
            return string.Empty;

        var bytes = new List<byte>(64);
        for (var i = 0; i < 10000; i++)
        {
            var b = Marshal.ReadByte(textPtr, i);
            if (b == 0)
                break;
            bytes.Add(b);
        }

        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    private void SendModified(IntPtr uiModule, string text, byte a4)
    {
        var bytes = Encoding.UTF8.GetBytes(text);

        var textPtr = Marshal.AllocHGlobal(bytes.Length + 30);
        var payloadPtr = Marshal.AllocHGlobal(400);
        try
        {
            Marshal.Copy(bytes, 0, textPtr, bytes.Length);
            Marshal.WriteByte(textPtr, bytes.Length, 0);

            Marshal.WriteInt64(payloadPtr, 0, textPtr.ToInt64());
            Marshal.WriteInt64(payloadPtr, 8, 64);
            Marshal.WriteInt64(payloadPtr, 16, bytes.Length + 1);
            Marshal.WriteInt64(payloadPtr, 24, 0);

            this.hook!.Original(uiModule, payloadPtr, IntPtr.Zero, a4);
        }
        finally
        {
            Marshal.FreeHGlobal(payloadPtr);
            Marshal.FreeHGlobal(textPtr);
        }
    }

    public void Dispose()
    {
        this.hook?.Disable();
        this.hook?.Dispose();
    }
}
