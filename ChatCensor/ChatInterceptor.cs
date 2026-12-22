using System;
using System.Runtime.InteropServices;
using System.Text;
using Dalamud.Hooking;
using Dalamud.Utility.Signatures;

namespace ChatCensor;

/// <summary>
/// Hooks the game function that processes a message typed into the chat box,
/// letting us read it, rewrite it, or swallow it before it is sent.
///
/// The function signature and the little "payload" struct it receives have been
/// stable in the FFXIV modding community for a long time (the same approach used
/// by XivCommon / ECommons to send chat programmatically). If a game patch ever
/// moves the function, the signature below is the one thing to update -- see the
/// note in the README. When the signature cannot be resolved the plugin still
/// loads; it simply does no filtering and logs an error.
/// </summary>
public sealed class ChatInterceptor : IDisposable
{
    // ProcessChatBox(UIModule* uiModule, Payload* message, IntPtr unused, byte a4)
    private const string ProcessChatBoxSignature =
        "48 89 5C 24 ?? 57 48 83 EC 20 48 8B FA 48 8B D9 45 84 C9";

    private delegate void ProcessChatBoxDelegate(IntPtr uiModule, IntPtr message, IntPtr unused, byte a4);

    // Resolved by Dalamud's signature attribute (see Setup()).
    [Signature(ProcessChatBoxSignature, DetourName = nameof(ProcessChatBoxDetour))]
    private Hook<ProcessChatBoxDelegate>? processChatBoxHook;

    private readonly ChatFilter filter;
    private readonly Configuration config;

    // FFXIV refuses chat messages longer than 500 UTF-8 bytes.
    private const int MaxMessageBytes = 500;

    public ChatInterceptor(ChatFilter filter, Configuration config)
    {
        this.filter = filter;
        this.config = config;
    }

    public void Setup()
    {
        try
        {
            Plugin.GameInterop.InitializeFromAttributes(this);

            if (this.processChatBoxHook is null)
            {
                Plugin.Log.Error(
                    "ChatCensor: could not resolve the ProcessChatBox signature. " +
                    "Filtering is disabled. The signature likely needs updating for this game patch.");
                return;
            }

            this.processChatBoxHook.Enable();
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
                            return; // swallow: never call the original

                        case FilterOutcome.Replace:
                            if (Encoding.UTF8.GetByteCount(result.Text) == 0)
                            {
                                if (this.config.ShowBlockNotice)
                                    Plugin.ChatGui.PrintError("[ChatCensor] Message blocked (empty after censoring).");
                                return;
                            }

                            if (Encoding.UTF8.GetByteCount(result.Text) <= MaxMessageBytes)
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
            // Never let an exception escape into the game; fall through to the original.
            Plugin.Log.Error(ex, "ChatCensor: error while filtering an outgoing message.");
        }

        this.processChatBoxHook!.Original(uiModule, message, unused, a4);
    }

    /// <summary>
    /// Reads the UTF-8 text out of the payload struct the game passed us.
    /// Layout: [0] char* text, [8] ulong unk1, [16] ulong length (incl. null), [24] ulong unk2.
    /// </summary>
    private static string ReadMessage(IntPtr message)
    {
        var textPtr = Marshal.ReadIntPtr(message, 0);
        var length = (int)Marshal.ReadInt64(message, 16); // includes trailing null
        if (textPtr == IntPtr.Zero || length <= 1)
            return string.Empty;

        var byteCount = length - 1;
        var buffer = new byte[byteCount];
        Marshal.Copy(textPtr, buffer, 0, byteCount);
        return Encoding.UTF8.GetString(buffer);
    }

    /// <summary>
    /// Builds a fresh payload holding <paramref name="text"/> and feeds it to the
    /// original game function, so the modified message is the one that gets sent.
    /// We allocate our own buffers and free them again; the game's original struct
    /// is left untouched.
    /// </summary>
    private void SendModified(IntPtr uiModule, string text, byte a4)
    {
        var bytes = Encoding.UTF8.GetBytes(text);

        var textPtr = Marshal.AllocHGlobal(bytes.Length + 30);
        var payloadPtr = Marshal.AllocHGlobal(400);
        try
        {
            Marshal.Copy(bytes, 0, textPtr, bytes.Length);
            Marshal.WriteByte(textPtr, bytes.Length, 0); // null terminator

            Marshal.WriteInt64(payloadPtr, 0, textPtr.ToInt64()); // char* text
            Marshal.WriteInt64(payloadPtr, 8, 64);                // unk1 (observed constant)
            Marshal.WriteInt64(payloadPtr, 16, bytes.Length + 1); // length incl. null
            Marshal.WriteInt64(payloadPtr, 24, 0);                // unk2

            this.processChatBoxHook!.Original(uiModule, payloadPtr, IntPtr.Zero, a4);
        }
        finally
        {
            Marshal.FreeHGlobal(payloadPtr);
            Marshal.FreeHGlobal(textPtr);
        }
    }

    public void Dispose()
    {
        this.processChatBoxHook?.Disable();
        this.processChatBoxHook?.Dispose();
    }
}
