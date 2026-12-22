# Chat Censor — complete step-by-step guide

This guide takes you from the zip file you were given all the way to your friend
installing the plugin in-game and getting automatic updates. It assumes you have
**never** built a Dalamud plugin before. Follow it top to bottom.

There are two ways to build:

- **Path A — GitHub (recommended).** GitHub's servers build the plugin for you. You
  need no particular operating system and nothing installed except Git (and even that
  is optional — there's a no-Git web option). **Most people should use this.**
- **Path B — Local on Windows.** You build on your own Windows PC. Covered in
  Appendix A.

Unless you specifically want to build locally, do **Path A**.

---

## Table of contents

1. [What you'll end up with](#0)
2. [Things you must replace (the only edits you make)](#1)
3. [Part 1 — Create a free GitHub account](#2)
4. [Part 2 — Create the repository](#3)
5. [Part 3 — Put the project into the repository](#4)
6. [Part 4 — Do a first build to read two required numbers](#5)
7. [Part 5 — Fill in `pluginmaster.json`](#6)
8. [Part 6 — Publish the first release](#7)
9. [Part 7 — Give your friend the link](#8)
10. [Part 8 — What your friend does in-game](#9)
11. [Part 9 — Releasing an update later](#10)
12. [Appendix A — Building locally on Windows](#A)
13. [Appendix B — Troubleshooting](#B)

---

<a id="0"></a>
## 1. What you'll end up with

A GitHub repository that:

- holds the plugin's source code,
- automatically builds the plugin whenever you push a version tag,
- publishes the built plugin as a downloadable **Release**,
- and serves a small file called `pluginmaster.json` that tells Dalamud where that
  download is.

Your friend pastes **one URL** into Dalamud once, and from then on installs and
updates Chat Censor from the normal in-game plugin list.

---

<a id="1"></a>
## 2. Things you must replace (the only edits you make)

Throughout this guide, replace these placeholders with your real values. Decide them
now and keep them handy:

| Placeholder    | Replace with                                              | Example          |
|----------------|-----------------------------------------------------------|------------------|
| `YOURUSER`     | Your GitHub username (you'll create it in Part 1)         | `katie-ffxiv`    |
| `YourName`     | Whatever name you want listed as the plugin author        | `Katie`          |

The repository name in this guide is always **`ChatCensor`**. If you name your repo
something else, substitute that everywhere too.

Only **two files** ever need editing, and the guide tells you exactly when:

- `ChatCensor/ChatCensor.csproj` — only if a build fails over the SDK version.
- `pluginmaster.json` — you fill this in once, in Part 5.

---

<a id="2"></a>
## 3. Part 1 — Create a free GitHub account

Skip this if you already have one.

1. Go to <https://github.com/signup>.
2. Enter an email, password, and a username. **The username you pick is your
   `YOURUSER` value** for the rest of this guide.
3. Verify your email when GitHub prompts you.

---

<a id="3"></a>
## 4. Part 2 — Create the repository

1. Go to <https://github.com/new>.
2. **Repository name:** type exactly:

   ```
   ChatCensor
   ```

3. **Description** (optional): `FFXIV chat word censor plugin`.
4. Set it to **Public** (simplest — a public repo lets your friend's Dalamud reach the
   files without any login). Private is possible but makes the download URLs awkward,
   so use Public unless you have a reason not to.
5. **Do NOT** tick "Add a README file", "Add .gitignore", or "Choose a license". Leave
   all three off — you want an empty repository.
6. Click **Create repository**.

You'll land on a page that says "Quick setup" and shows a URL like
`https://github.com/YOURUSER/ChatCensor.git`. Keep this tab open.

---

<a id="4"></a>
## 5. Part 3 — Put the project into the repository

First, unzip the `ChatCensor.zip` you were given somewhere on your computer. You should
have a folder named `ChatCensor` containing `ChatCensor.sln`, `pluginmaster.json`, a
`ChatCensor` subfolder, a `.github` folder, and the various `.md` files.

Now pick **one** of the two options below.

### Option 3A — Using Git on the command line (recommended)

**If you don't have Git:** install it from <https://git-scm.com/downloads>, accept all
the default options, then restart your terminal.

Open a terminal:

- **Windows:** press Start, type `powershell`, open **Windows PowerShell**.
- **macOS:** open **Terminal** (Applications → Utilities).
- **Linux:** open your terminal.

Go into the unzipped project folder. Replace the path with wherever you unzipped it:

```bash
cd "path/to/ChatCensor"
```

For example on Windows if it's in Downloads:

```powershell
cd "$HOME\Downloads\ChatCensor"
```

Confirm you're in the right place — this should list `ChatCensor.sln` and
`pluginmaster.json`:

```bash
ls
```

Now run these commands **one block at a time**. The first time you push, GitHub will
pop up a login window — sign in there.

```bash
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/YOURUSER/ChatCensor.git
git push -u origin main
```

(Replace `YOURUSER` in that fifth line with your GitHub username.)

Refresh your repository page on GitHub — you should now see all the files.

### Option 3B — No Git, using the website

1. On your empty repository page, click the link **"uploading an existing file"**
   (it's in the "Quick setup" text), or go to
   `https://github.com/YOURUSER/ChatCensor/upload/main`.
2. Open the unzipped `ChatCensor` folder on your computer. Select **everything inside
   it** and drag it onto the GitHub upload area.
   - **Important:** the `.github` folder (which holds the build instructions) can be
     hidden by your file manager. On Windows, enable **View → Hidden items** in File
     Explorer; on macOS press **Cmd+Shift+.** in Finder — then make sure the `.github`
     folder is included in what you drag.
3. At the bottom, in the commit message box, type `Initial commit`, then click
   **Commit changes**.

---

<a id="5"></a>
## 6. Part 4 — Do a first build to read two required numbers

`pluginmaster.json` needs two values that only exist **after** a build:

- **`AssemblyVersion`** — the plugin's version number.
- **`DalamudApiLevel`** — which Dalamud generation it was built against. If this is
  wrong, the plugin will show up as "incompatible" and your friend won't be able to
  install it, so we read the real value rather than guessing.

Let's run a build on GitHub to get them:

1. On your repository page, click the **Actions** tab (top of the page).
2. If GitHub shows a banner asking to enable workflows, click **"I understand my
   workflows, go ahead and enable them"**.
3. In the left sidebar click the workflow named **Build**.
4. On the right, click the **Run workflow** dropdown button → leave the branch as
   `main` → click the green **Run workflow**.
5. Wait ~1–3 minutes. Refresh the page; a run appears. Click into it and wait until it
   shows a green tick.
6. On that run's summary page, scroll to the bottom to the **Artifacts** section and
   download the artifact named **`ChatCensor`**. It downloads as a `.zip`.
7. Open that downloaded zip. Inside is a file called **`latest.zip`** — open that too.
   Inside *it* is a file named **`ChatCensor.json`**. Open it in any text editor
   (Notepad is fine).
8. Find and write down these two lines:

   ```json
   "AssemblyVersion": "1.0.0.0",
   "DalamudApiLevel": 12,
   ```

   Your numbers may differ — use **whatever is actually in that file**.

> If the build failed on the "Setup .NET" step, jump to
> [Appendix B](#B) — it's almost always a one-line fix, then re-run from step 4.

---

<a id="6"></a>
## 7. Part 5 — Fill in `pluginmaster.json`

Now edit `pluginmaster.json` in your repository. The easiest way:

1. On your repo page, click `pluginmaster.json`.
2. Click the **pencil icon** (Edit this file) in the top-right of the file view.
3. Change the placeholder values. Here is the full file — paste this in, replacing the
   four marked values with yours:

```json
[
  {
    "Author": "YourName",
    "Name": "Chat Censor",
    "InternalName": "ChatCensor",
    "AssemblyVersion": "1.0.0.0",
    "Description": "Intercepts your own outgoing chat messages. Each rule either replaces a matched word with other text, or blocks the whole message from being sent. Supports whole-word, substring or regex matching, case sensitivity and per-rule toggles. Open settings with /chatcensor.",
    "Punchline": "Censor or block words you type into chat.",
    "RepoUrl": "https://github.com/YOURUSER/ChatCensor",
    "ApplicableVersion": "any",
    "Tags": [ "chat", "filter", "censor" ],
    "DalamudApiLevel": 12,
    "LoadRequiredState": 0,
    "IconUrl": "",
    "DownloadLinkInstall": "https://github.com/YOURUSER/ChatCensor/releases/latest/download/latest.zip",
    "DownloadLinkUpdate": "https://github.com/YOURUSER/ChatCensor/releases/latest/download/latest.zip",
    "DownloadLinkTesting": "https://github.com/YOURUSER/ChatCensor/releases/latest/download/latest.zip"
  }
]
```

The four values to set:

- `"Author"` → your name.
- `"AssemblyVersion"` → the value you read in Part 4.
- `"DalamudApiLevel"` → the number you read in Part 4 (replace the `12`).
- every `YOURUSER` (there are four: `RepoUrl` and three `DownloadLink…` lines) → your
  GitHub username.

4. Scroll down, commit message `Fill in pluginmaster`, click **Commit changes**.

(If you prefer editing locally: change the file, then
`git add pluginmaster.json`, `git commit -m "Fill in pluginmaster"`, `git push`.)

---

<a id="7"></a>
## 8. Part 6 — Publish the first release

A "release" is what actually puts `latest.zip` at the download URL. Pushing a **tag**
triggers the build workflow to create one automatically.

### If you used Git (Option 3A)

Run, in the project folder:

```bash
git tag v1.0.0
git push origin v1.0.0
```

### If you used the website (Option 3B)

1. Go to `https://github.com/YOURUSER/ChatCensor/releases/new`.
2. In **Choose a tag**, type `v1.0.0` and click **"Create new tag: v1.0.0 on
   publish"**.
3. **Release title:** `v1.0.0`.
4. Click **Publish release**.

Either way, go to the **Actions** tab and watch the **Build** run triggered by the
tag. When it finishes (green tick), open the **Releases** section of your repo
(right-hand side of the main page, or `.../releases`). You should see **v1.0.0** with
**`latest.zip`** listed under Assets. If `latest.zip` is there, hosting is live.

> Quick sanity check: open this URL in your browser (with your username) —
> `https://github.com/YOURUSER/ChatCensor/releases/latest/download/latest.zip`
> It should download `latest.zip`. That's the exact link Dalamud will use.

---

<a id="8"></a>
## 9. Part 7 — Give your friend the link

The link your friend needs is the **raw** address of `pluginmaster.json`:

```
https://raw.githubusercontent.com/YOURUSER/ChatCensor/main/pluginmaster.json
```

Replace `YOURUSER` with your username. (If your default branch is `master` rather than
`main`, use `master` in the URL.)

Open that URL in your own browser first — you should see the JSON text you committed.
If you see it, send that same URL to your friend.

---

<a id="9"></a>
## 10. Part 8 — What your friend does in-game

Send these steps to your friend verbatim:

1. Launch the game through **XIVLauncher** and log in to a character.
2. In the game's chat box, type this and press Enter:

   ```
   /xlsettings
   ```

3. In the window that opens, click the **Experimental** tab.
4. Scroll down to the **Custom Plugin Repositories** section.
5. In the empty text box, paste the link you were given:

   ```
   https://raw.githubusercontent.com/YOURUSER/ChatCensor/main/pluginmaster.json
   ```

6. Click the **+** button to the right of the box (the row should turn into a saved
   entry), then click **Save and Close** at the bottom.
7. Open the plugin installer by typing in chat:

   ```
   /xlplugins
   ```

8. In the search box, type `Chat Censor`. It should appear in the list. Click it, then
   click **Install**.
9. Type this to open the settings and start adding words:

   ```
   /chatcensor
   ```

If Chat Censor doesn't appear in step 8, see the "friend can't see the plugin" entry
in [Appendix B](#B).

---

<a id="10"></a>
## 11. Part 9 — Releasing an update later

Whenever you change the plugin (new words feature, a fix, etc.):

1. **Bump the version** in `ChatCensor/ChatCensor.csproj`. Find this line:

   ```xml
   <Version>1.0.0.0</Version>
   ```

   and raise it, e.g. to `1.0.1.0`.

2. **Match it in `pluginmaster.json`** — set `"AssemblyVersion"` to the same
   `1.0.1.0`. (Only change `DalamudApiLevel` if a game/Dalamud update made your build
   report a new one — re-check it the way you did in Part 4 if a big patch landed.)

3. Commit both files and push a new tag:

   ```bash
   git add .
   git commit -m "Update to 1.0.1"
   git push
   git tag v1.0.1
   git push origin v1.0.1
   ```

   (Website users: edit the two files via the pencil icon and commit, then create a new
   release with tag `v1.0.1` as in Part 6.)

The tag triggers a build + new release. Because the download URL always points at the
*latest* release, and Dalamud sees the higher `AssemblyVersion`, your friend simply
gets an update prompt in `/xlplugins`. They don't re-add anything.

---

<a id="A"></a>
## Appendix A — Building locally on Windows

Use this only if you'd rather not use GitHub Actions. **Windows only.**

1. Install the **.NET SDK** (not just the runtime) from
   <https://dotnet.microsoft.com/download>. Recent Dalamud needs the **.NET 9 SDK**;
   older Dalamud needs **.NET 8**. If unsure, install .NET 9.
2. Install **XIVLauncher** and launch the game once with Dalamud enabled, so the
   Dalamud dev libraries exist on your PC. (XIVLauncher.Core / Steam Deck users: set an
   environment variable `DALAMUD_HOME` pointing at the
   `…/XIVLauncher/addon/Hooks/dev` folder.)
3. Open **PowerShell**, go to the project folder, and build:

   ```powershell
   cd "$HOME\Downloads\ChatCensor"
   dotnet build -c Release
   ```

4. The finished plugin is at:

   ```
   ChatCensor\bin\x64\Release\ChatCensor\latest.zip
   ```

   and the manifest you read values from (Part 4) is the `ChatCensor.json` beside it.

You can then either still host via GitHub (upload this `latest.zip` as a release
asset), or use the dev-plugin route: `/xlsettings` → Experimental → **Dev Plugin
Locations** → add the folder containing the built `ChatCensor.dll`.

---

<a id="B"></a>
## Appendix B — Troubleshooting

**The GitHub build failed on "Setup .NET" / "Build".**
Almost always a .NET version mismatch. Edit `.github/workflows/build.yml`, find:

```yaml
dotnet-version: 9.0.x
```

If your Dalamud is older, change it to `8.0.x`. Commit, then re-run the workflow
(Actions → Build → Run workflow). Conversely, if the error mentions the
`Dalamud.NET.Sdk` version, open `ChatCensor/ChatCensor.csproj`, look at the first line:

```xml
<Project Sdk="Dalamud.NET.Sdk/13.0.0">
```

and set the version to the one the official sample plugin currently uses
(<https://github.com/goatcorp/SamplePlugin> → `SamplePlugin.csproj`, first line).

**The `latest.zip` download link gives a 404.**
The release hasn't been published yet, or the build that attaches `latest.zip` hasn't
finished. Confirm the **Releases** page lists `latest.zip` under Assets for your newest
tag. If the Actions run is still going, wait for the green tick.

**Your friend can't see "Chat Censor" in `/xlplugins`.**
- Double-check the repository URL they added is the **raw** one
  (`raw.githubusercontent.com/...`), not the normal `github.com/...` page URL.
- The most common cause is a wrong `DalamudApiLevel` in `pluginmaster.json`. If it
  doesn't match their current Dalamud, the plugin is hidden as incompatible. Re-read
  the real value (Part 4) and correct it. After a major game patch the API level can
  change, so a plugin that "suddenly disappeared" usually just needs a rebuild and an
  updated `DalamudApiLevel`.
- Have them click the refresh/reload icon in the `/xlplugins` window after adding the
  repo.

**The plugin installs but typing a banned word does nothing.**
Open `/xllog` and look for a line from ChatCensor about the signature not resolving.
That means a game patch moved the internal chat function; update the signature near the
top of `ChatCensor/ChatInterceptor.cs` (see the note in `README.md`), rebuild, and
release a new version.
