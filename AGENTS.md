# TextAdvance Taiwan API 13 branch

`api13` keeps NightmareXIV/TextAdvance at an earlier Dalamud API 13 revision than its last one, for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep the `ECommons` submodule at `f2553bcd04034d258db62439abdfe8021d04c65b` and `NightmareUI` at `28463f8c25fb167abccace2da98765ad23f0268b`. Upstream's later pins target `net10.0-windows7.0` (API 14) and fail restore against the plugin's `net9.0-windows` project.
- `TextAdvance/Lang.cs` strings are compared with game text, and `ExecConfirmCutsceneSkip` clicks on a match. A phrase added there must come from the Taiwan client's own sheets (a Lumina read or a recorded sample), never a translation, and must identify only the intended dialog.
