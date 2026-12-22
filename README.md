# Chat Censor for FFXIV because I have to

A client-side plugin that filters your own outgoing chat messages before they
are sent. Each rule either:

- **Replaces** a matched word with other text (e.g. `badword` → `****`, or force a
  different word), or
- **Blocks** the whole message from being sent at all.

Matching supports whole-word, substring ("contains") or full **regex**, with an
optional case-sensitive toggle and a per-rule enable switch. Blocking always takes
precedence over replacing, so a message containing a blocked word is never sent.

Everything happens locally on your client and only affects messages you type.

---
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

