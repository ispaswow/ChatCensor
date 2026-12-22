# Hosting Chat Censor as a custom Dalamud repository

This lets your friend install the plugin from Dalamud's plugin installer and get
automatic updates whenever you publish a new build. The whole thing is free on GitHub.

The idea: you host two things — a packaged plugin **zip** and a small
**`pluginmaster.json`** that points at that zip. Your friend adds the raw URL of
`pluginmaster.json` to Dalamud as a "Custom Plugin Repository".

---

## One-time setup

### 1. Build the plugin (Release)

On a Windows machine with the .NET SDK and Dalamud installed (see README.md):

```powershell
dotnet build -c Release
```

Look in `ChatCensor\bin\x64\Release\ChatCensor\`. You should see:

- `ChatCensor.dll`
- `ChatCensor.json`
- **`latest.zip`**  ← this is the packaged plugin (DalamudPackager makes it automatically)

Open the generated `ChatCensor.json` (the one in that output folder, not the one in
source) and note two values — you need them for `pluginmaster.json`:

- `AssemblyVersion`
- `DalamudApiLevel`

### 2. Put the project on GitHub

Create a new GitHub repo (public is simplest) and push the project to it.

### 3. Fill in `pluginmaster.json`

Edit `pluginmaster.json` (in the repo root) and replace the placeholders:

- `YOURUSER` → your GitHub username, in all three `DownloadLink*` URLs and `RepoUrl`.
- `AssemblyVersion` → the value you noted from the built manifest.
- `DalamudApiLevel` → the value you noted from the built manifest.
  **This must match**, or Dalamud will hide the plugin as "outdated/incompatible".
- `Author` → your name.

The `DownloadLink*` URLs use GitHub's `releases/latest/download/latest.zip` form,
which always resolves to the newest release's attached `latest.zip` — so these URLs
never have to change again.

Commit `pluginmaster.json` to the repo.

### 4. Publish a Release

On GitHub: **Releases → Draft a new release**. Give it a tag (e.g. `v1.0.0`), and
**attach the `latest.zip`** you built in step 1 as a release asset. Publish it.

### 5. Give your friend the repository URL

It's the **raw** URL of `pluginmaster.json`:

```
https://raw.githubusercontent.com/YOURUSER/ChatCensor/main/pluginmaster.json
```

(Use `master` instead of `main` if that's your default branch.)

---

## What your friend does (once)

1. In-game: `/xlsettings` → **Experimental** tab.
2. Under **Custom Plugin Repositories**, paste the raw `pluginmaster.json` URL, press
   the **+**, then **Save**.
3. Open `/xlplugins`, search **Chat Censor**, and install it.
4. `/chatcensor` to open settings.

That's it. They'll get update prompts automatically.

---

## Publishing an update later

1. Bump `<Version>` in `ChatCensor/ChatCensor.csproj` (e.g. `1.0.1.0`).
2. `dotnet build -c Release` → new `latest.zip`.
3. Update `AssemblyVersion` in `pluginmaster.json` to match, commit it.
   (Also bump `DalamudApiLevel` if a game/Dalamud update changed it — rebuild and
   re-read the generated manifest to check.)
4. Draft a new GitHub Release with the new tag and attach the new `latest.zip`.

Dalamud sees the higher `AssemblyVersion` and offers your friend the update.

---

## Even simpler, if you don't want GitHub Releases

You can skip Releases entirely and commit `latest.zip` straight into the repo, then
point the `DownloadLink*` fields at its raw URL:

```
https://raw.githubusercontent.com/YOURUSER/ChatCensor/main/latest.zip
```

Updating then just means rebuilding, replacing `latest.zip` + bumping
`AssemblyVersion` in `pluginmaster.json`, and committing. Releases are the tidier
convention, but for one friend either works.

## Building automatically with GitHub Actions (no local Windows needed)

The repo includes `.github/workflows/build.yml`. Because the project uses
`Dalamud.NET.Sdk`, the build downloads Dalamud itself — so a clean GitHub runner can
build the plugin with nothing installed on your own machine.

- **Manual build:** Actions tab → "Build" → **Run workflow**. The `latest.zip` is
  attached to that run as a downloadable artifact.
- **Build + publish a Release:** push a tag:

  ```
  git tag v1.0.0
  git push origin v1.0.0
  ```

  The workflow builds and creates a GitHub Release for that tag with `latest.zip`
  attached — which is exactly what the `DownloadLink*` URLs in `pluginmaster.json`
  point at. So your release step (step 4 above) becomes "push a tag".

You still fill in `pluginmaster.json` once (step 3), and bump its `AssemblyVersion`
(and `DalamudApiLevel` when it changes) on each update. If the build fails on the
.NET setup step, change `dotnet-version` in the workflow to match your SDK (9.0.x for
recent Dalamud, 8.0.x for older).

## Zero-hosting fallback

If you'd rather not host anything at all, just send your friend the built
`ChatCensor.dll` + `ChatCensor.json`, and have them add that folder under
`/xlsettings` → Experimental → **Dev Plugin Locations**. No repo, but no auto-updates
either — you'd re-send the files each time.
