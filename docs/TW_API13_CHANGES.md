# TextAdvance Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/NightmareXIV/TextAdvance> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `adde7fb7582d41c6e3baba739f0195a4e8ac2845` ("Merge pull request #50 from dlunch/kr", 2025-11-23). No tag; `git describe` gives `3.2.4.7-5-gadde7fb`. GitHub created it when it merged PR #50 into `master` on 2025-11-22 UTC, and it stayed the `master` tip until the 7.4 commits of 2025-12-17. At this commit `TextAdvance/TextAdvance.csproj` targets `net9.0-windows` with `DalamudPackager` 2.1.13 and `Version` 3.2.4.7, and `TextAdvance/TextAdvance.json` declares `DalamudApiLevel` 13.
- Evidence for the API 13 boundary: `3c1b57155a2ad881a657c7ee94f4c914952f0689` ("7.4", tag 3.2.4.8, 2025-12-17) moves the project to `net10.0-windows7.0` and the manifest to `DalamudApiLevel` 14. Its first-parent chain back to the base holds three more commits from the same day, and none of them is usable on the Taiwan client:
  - `1a7a934ba7dddd7d1f575d522a3ad2d7777207d0` ("7.4") moves `ECommons` to `eaf785e` and `NightmareUI` to `63c51d7`. Both target `net10.0-windows7.0`, so restore fails with NU1201 against the plugin's `net9.0-windows` project.
  - `ab42eee821e7f857199924fd4457f31d2efd65c9` merges the base into `ab04799`, so it differs from the base only by `ab04799`.
  - `ab04799e274455e86c49532a9979485fb4ccbbc5` ("7.4") moves `ECommons` by one csproj-only commit and rewrites `TextAdvance/Executors/ExecConfirmCutsceneSkip.cs` to compare each SelectString entry, rather than the prompt, with `Lang.SkipCutsceneStr`. The entries are the answer options, so the cutscene-skip confirmation never matches. Upstream restored prompt matching in `06b4995fd86d51d1363cfcce9548857472f21f61` (2026-04-29), after it had left API 13.
- Submodules used by the build: `ECommons` `f2553bcd04034d258db62439abdfe8021d04c65b`, `NightmareUI` `28463f8c25fb167abccace2da98765ad23f0268b`. `ClickLib` (`a5f5809dfcc628a92e19b35cb2534efca9075aad`) is checked out but only `TextAdvance/TextAdvance - Backup.csproj` references it, so the plugin does not compile its bundled FFXIVClientStructs.
- Upstream keeps no Taiwan branch (`git ls-remote --heads upstream` lists only `master`).
- Other remotes compared: `reference` (`cycleapple/TextAdvance`, branch `api13-tw`, tip `f8a7cf50cfee8b860727fd01e7e5383b943cd520`). Its merge base with upstream is `5716d5a4b8647accc636e907eb2ff99118741f0b`, the branch commit of upstream PR #51 ("Add: Item quality selection for RF"), which upstream merged only on 2026-05-03 (`9dee627`). Its one commit, "Localize TextAdvance interface for zh-TW", translates interface and log strings, raises `Version` to 3.2.4.8, and replaces `AgentMap` `IsFlagMarkerSet` and `FlagMapMarker` in `TextAdvance/Navmesh/MoveManager.cs` with `FlagMarkerCount` and `FlagMapMarkers[0]`. The Taiwan `FFXIVClientStructs.dll` (0.0.6966.0) has no `IsFlagMarkerSet` or `FlagMapMarker` member, and the base reads the same fields through the ECommons extension members in `ECommons/ECommons/CSExtensions/AgentMapExtensions.cs`, so that edit changes nothing at runtime. None of it is ported.

## Changes

- Traditional Chinese (Taiwan) interface localization: added `TextAdvance/Loc.cs`, embedded `TextAdvance/Localization/zh-TW.json` (146 catalog entries) in `TextAdvance/TextAdvance.csproj`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the player-facing strings of `TextAdvance.cs`, `Gui/`, `Executors/ExecPickReward.cs`, `Navmesh/MoveManager.cs`, `Memory.cs` and `Utils.cs` in `Loc.T`/`Loc.F`, active only while Dalamud's `UiLanguage` is `tw`. The `/at` help message is a raw string, so its line endings are normalized to `\n` before the catalog lookup. Hard-coded: `Punchline` in `TextAdvance/TextAdvance.json`. Kept English: `Lang.cs` and the Splatoon destination names (game-text matchers), the overlay feature abbreviations (QA, QC, RP, CS, CC, RH, RF, TS, IN), navigation status lines that go to both the log and chat, the reward-order and key names drawn by `ECommons`, and every string inside the `ECommons` and `NightmareUI` submodules.
- Traditional Chinese, gap round: the two Keybinds combos (`Gui/TabConfig.cs`) pass `ImGuiEx.EnumCombo` a name for `Button.NONE`, `Loc.T("None")` (「無」); `ALT`, `SHIFT` and `CTRL` stay key names.
- Traditional Chinese, review fixes: the Keybinds combos (`Gui/TabConfig.cs`) name `Button.NONE` with `Loc.Label("NONE")`: English shows `NONE` again, as upstream's enum name did, and under `tw` 「無」 keeps `NONE` as its selectable ID.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`. The project has no lock file.

Build command, run from the repository root after `git submodule update --init --recursive`:

```bash
dotnet restore TextAdvance/TextAdvance.csproj "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build TextAdvance/TextAdvance.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `adde7fb7582d41c6e3baba739f0195a4e8ac2845`. The branch adds only these docs on top, so its source is identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 3.2.4.7.
- Package: `TextAdvance/bin/Release/TextAdvance/latest.zip`.
- `latest.zip` SHA-256: `ffb7d7612ffd5f9d1e00ba6ff3e61753f166840597978af7a17343c0897be484`.

Signature scan against the Taiwan `ffxiv_dx11.exe` on 2026-11-27 (`scripts/sigscan.py` in the home repository): 444 patterns. The 17 outside FFXIVClientStructs (16 in `ECommons`, 1 in `TextAdvance/Memory.cs`) each match once. The 172 missing patterns are all in `ClickLib/lib/FFXIVClientStructs`, which the build does not use.

## Runtime verification

Confirmed in game: none.

Checked against the Taiwan client's data: `Addon` row 281 reads `要跳過這段過場動畫嗎？`, which is the Traditional Chinese entry of `Lang.SkipCutsceneStr`, so the base's prompt match can recognise the cutscene-skip dialog. No other cell of the Taiwan sheets contains `要跳過這段過場動畫嗎` (`.local/tw_strings.tsv` in the home repository), so the match identifies only that dialog.

Pending in the Taiwan client:

- Load and reload TextAdvance.
- Talk, quest accept (`JournalAccept` button 44), quest complete (`JournalResult` button 37) and request hand-in advance on their own.
- The cutscene-skip confirmation selects the first option. The match reads `UldManager.NodeList[3]` of `SelectString`.
- Optional-reward picking: `ReaderJournalResult` AtkValue indices 0, 6 and 11, the `JournalCanvasInputData` layout, and the `AtkComponentJournalCanvas` receive-event hook.
- Quest ID read from `JournalAccept` AtkValue 266 (`TextAdvance/Readers/ReaderJournalAccept.cs`).
- Navmesh move-to-quest and move-to-flag (`/at mtq`, `/at mtf`).
- With Dalamud's language set to `tw`, the Keybinds section's two hold-key combos show 「無」 for no key and still save the choice; in English they show `NONE`.
- With Dalamud's language set to `tw`, the settings window tabs, the overlay's "paused externally" text, the request wait overlay, the `/at` toggle toast, the `/at g` notifications, the reward-pick chat lines, the `/at mtf` warnings and the `/at` help in `/xlhelp` show Traditional Chinese; after switching Dalamud to English they show English.
- Keybinds after the review fixes: in English both combos show `NONE`; under `tw` 「無」, and choosing it or a key still saves.

Known limitation, same as upstream on the Japanese, German and French clients: `Lang.CofferOf*` holds only English and Korean words, so the gear-coffer reward method cannot pick the role's coffer by name and falls back to a random coffer chosen by icon.

## Rebase policy

Do not move `api13` to `ab04799`, `ab42eee`, `1a7a934` or any later upstream revision: the first two carry the broken cutscene-skip match, and from `1a7a934` on the submodules target API 14. Cherry-pick a later upstream fix individually, only once it builds against the Taiwan Dalamud with the pinned submodules and its signatures match the Taiwan executable. Keep the base above when rebuilding or distributing this branch.
