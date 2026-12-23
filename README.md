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
## Installing it

1. Open plugins with `/xlplugins` and click Settings
2. Go to the Experimental tab and add: `https://raw.githubusercontent.com/ispaswow/ChatCensor/main/pluginmaster.json` as a custom repository
3. You should now see Chat Censor in your All Plugins list!

## Using it

- `/chatcensor` — open the settings window.
- `/chatcensor on` / `/chatcensor off` — quickly toggle all filtering.

In the window, **+ Add rule**, type the word or pattern, pick **Whole word /
Contains / Regex**, choose **Replace** (and the replacement text) or **Block**, and
optionally make it case-sensitive (the `Aa` checkbox). Changes save immediately.

