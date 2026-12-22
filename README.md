# Chat Censor — a Dalamud plugin for FFXIV

A client-side plugin that filters **your own** outgoing chat messages before they
are sent. Each rule either:

- **Replaces** a matched word with other text (e.g. `badword` → `****`, or force a
  different word), or
- **Blocks** the whole message from being sent at all.

Matching supports whole-word, substring ("contains") or full **regex**, with an
optional case-sensitive toggle and a per-rule enable switch. Blocking always takes
precedence over replacing, so a message containing a blocked word is never sent.

Everything happens locally on your client and only affects messages **you** type.

---

## ⚠️ Read this first

Final Fantasy XIV has **no official plugin/mod API**. This plugin runs under
**Dalamud**, loaded by **XIVLauncher** (FFXIVQuickLauncher). Square Enix's Terms of
Service prohibit all third-party tools. Dalamud is very widely used and bans tied to
passive plugins like this are uncommon, but the risk is not zero — that's a personal
decision. Don't use this (or any Dalamud plugin) on an account you're not willing to
risk.

---

## Building

**Requirements**

- Windows (Dalamud plugins build and run on Windows only).
- The **.NET SDK** that matches your Dalamud (recent Dalamud needs .NET 9; slightly
  older needs .NET 8). Install the SDK, not just the runtime.
- **Dalamud installed** via XIVLauncher — this puts the Dalamud dev libraries in
  `%AppData%\XIVLauncher\addon\Hooks\dev\`, which the build needs.
  (XIVLauncher.Core / non-default setups: set the `DALAMUD_HOME` environment variable
  to that `dev` folder.)

**One thing to set before building**

Open `ChatCensor/ChatCensor.csproj` and make sure the SDK version on the first line
matches your installed Dalamud:

```xml
<Project Sdk="Dalamud.NET.Sdk/13.0.0">
```

If a build fails over the SDK version or the plugin later refuses to load with an
"API level" mismatch, set this number to whatever the current official sample plugin
uses: https://github.com/goatcorp/SamplePlugin → `SamplePlugin.csproj` (first line).

**Build**

```powershell
dotnet build -c Release
```

The loadable plugin is produced at:

```
ChatCensor\bin\x64\Release\ChatCensor\ChatCensor.dll
```

(and a matching `ChatCensor.json` alongside it).

## Installing it for testing (dev plugin)

1. In-game, open the Dalamud settings: `/xlsettings` → **Experimental**.
2. Under **Dev Plugin Locations**, add the full path to the built `ChatCensor.dll`
   (the one under `bin\x64\Release\ChatCensor\`).
3. Open the plugin installer `/xlplugins` → **Dev Tools** → **Installed Dev Plugins**,
   and enable **Chat Censor**.

To hand it to your friend without them building it, just send them that
`ChatCensor.dll` + `ChatCensor.json` pair and have them point a Dev Plugin Location at
the folder.

## Using it

- `/chatcensor` — open the settings window.
- `/chatcensor on` / `/chatcensor off` — quickly toggle all filtering.

In the window, **+ Add rule**, type the word or pattern, pick **Whole word /
Contains / Regex**, choose **Replace** (and the replacement text) or **Block**, and
optionally make it case-sensitive (the `Aa` checkbox). Changes save immediately.

---

## How it works (for whoever maintains it)

The game routes a message you type in the chat box through an internal function
(`ProcessChatBox`). The plugin hooks that function:

- `ChatInterceptor.cs` resolves the function by **signature**, reads the UTF-8 text
  out of the little payload struct the game passes (`[0]` text pointer, `[16]` length),
  and runs it through the filter.
- **Block** → the detour returns without calling the original, so nothing is sent.
- **Replace** → the detour builds a *fresh* payload holding the new text and calls the
  original with that, leaving the game's own struct untouched.
- **Pass** → the original is called unchanged.

`ChatFilter.cs` / `CensorRule.cs` hold the matching and replacement logic;
`Configuration.cs` persists the rules; `ConfigWindow.cs` is the ImGui settings UI.

### If a game patch breaks it

The one patch-sensitive piece is the signature near the top of `ChatInterceptor.cs`:

```csharp
private const string ProcessChatBoxSignature =
    "48 89 5C 24 ?? 57 48 83 EC 20 48 8B FA 48 8B D9 45 84 C9";
```

If the plugin loads but does nothing and the log (`/xllog`) shows
"could not resolve the ProcessChatBox signature", that's what to update. The current
value is the long-standing community one used by libraries such as **XivCommon** and
**ECommons**; checking their current `Chat` source is the quickest way to get a fresh
signature. The payload struct layout (text pointer at offset 0, length at offset 16)
has been stable alongside it.

### Known limitations

- Rewriting a message that contains an **auto-translate** entry together with a matched
  word can drop the auto-translate payload (the text is rebuilt from plain UTF-8).
  Messages with no match are passed through untouched, so this only affects messages
  that are actually being censored.
- The game caps chat at ~500 bytes; if a replacement pushes a message over that, the
  plugin sends it unmodified and logs a warning rather than truncating mid-word.
