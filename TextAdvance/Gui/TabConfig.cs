using Dalamud.Interface.Components;
using ECommons.SplatoonAPI;
using Lumina.Excel.Sheets;
using NightmareUI.PrimaryUI;

namespace TextAdvance.Gui;

internal static class TabConfig
{
    public static string Filter = "";
    internal static void Draw()
    {
        if (P.BlockList.Count > 0)
        {
            ImGuiEx.TextWrapped(EColor.RedBright, Loc.F("TextAdvance is stopped by these plugins: {0}", string.Join(",", P.BlockList)));
            if (ImGui.SmallButton(Loc.T("Remove all locks")))
            {
                P.BlockList.Clear();
            }
        }

        if (S.IPCProvider.IsInExternalControl())
        {
            ImGuiEx.TextWrapped(EColor.RedBright, Loc.F("TextAdvance is externally controlled by {0}. All your settings are being ignored.", S.IPCProvider.Requester));
            if (ImGui.SmallButton(Loc.T("Cancel external control")))
            {
                S.IPCProvider.Requester = null;
                S.IPCProvider.ExternalConfig = null;
            }
        }

        new NuiBuilder()
        .Section(Loc.T("Plugin operation"))
        .Widget(() =>
        {
            ImGui.Checkbox(Loc.T("Enable plugin (non-persistent)"), ref P.Enabled);
            ImGui.Checkbox(Loc.T("Don't auto-disable plugin on logout"), ref C.DontAutoDisable);
            ImGui.Checkbox(Loc.T("Enable quest target indicators (global, persistent)"), ref C.QTIEnabled);
            ImGui.Indent();
            ImGui.Checkbox(Loc.T("Enable indicators when plugin is disabled"), ref C.QTAEnabledWhenTADisable);
            ImGui.Checkbox(Loc.T("Enable finder when plugin is disabled"), ref C.QTAFinderEnabledWhenTADisable);
            if (C.QTIEnabled)
            {
                if (!Splatoon.IsConnected())
                {
                    ImGuiEx.TextWrapped(EColor.PurpleBright, Loc.T("You need to have Splatoon plugin installed and enabled for quest target indicators to work"));
                }
            }
            ImGui.Unindent();
            ImGui.SetNextItemWidth(150f);
            ImGui.SliderFloat(Loc.T("Auto-interact max radius"), ref C.AutoInteractMaxRadius, 3f, 10f);
            ImGuiEx.HelpMarker(Loc.T("Lowering this radius may cause issues"), ImGuiColors.DalamudOrange, FontAwesomeIcon.ExclamationTriangle.ToIconString());
        })

        .Section(Loc.T("Keybinds"))
        .Widget(() =>
        {
            ImGui.Text(Loc.T("Button to hold to temporarily disable plugin when active:"));
            ImGui.SetNextItemWidth(200f);
            ImGuiEx.EnumCombo("##HoldDisable", ref C.TempDisableButton, new Dictionary<Button, string> { [Button.NONE] = Loc.Label("NONE") });
            ImGui.Text(Loc.T("Button to hold to temporarily enable plugin when inactive:"));
            ImGui.SetNextItemWidth(200f);
            ImGuiEx.EnumCombo("##HoldEnable", ref C.TempEnableButton, new Dictionary<Button, string> { [Button.NONE] = Loc.Label("NONE") });
        })

        .Section(Loc.T("Functions"))
        .Widget(() =>
        {
            ImGui.Checkbox(Loc.T("Automatic quest accept (QA)"), ref C.MainConfig.EnableQuestAccept);
            ImGuiComponents.HelpMarker(Loc.T("Automatically accepts new quests when talking to quest initiating NPC"));
            ImGui.Checkbox(Loc.T("Automatic quest complete (QC)"), ref C.MainConfig.EnableQuestComplete);
            ImGuiComponents.HelpMarker(Loc.T("Automatically completes quests when talking to NPC that completes quest"));
            ImGui.Checkbox(Loc.T("Automatic reward pick (RP)"), ref C.MainConfig.EnableRewardPick);
            ImGuiComponents.HelpMarker(Loc.T("Automatically picks quest completion reward based on simple rules that are configured below"));
            ImGui.Checkbox(Loc.T("Automatic talk skip (TS)"), ref C.MainConfig.EnableTalkSkip);
            ImGuiComponents.HelpMarker(Loc.T("Automatically advances most of the subtitles. Some subtitles may only be advanced manually still."));
            ImGui.Checkbox(Loc.T("Auto-confirm request handins (RH)"), ref C.MainConfig.EnableRequestHandin);
            ImGuiComponents.HelpMarker(Loc.T("Automatically confirms most of item requests once filled. Some requests may not be automatically confirmed."));
            ImGui.Checkbox(Loc.T("Automatic request fill (RF)"), ref C.MainConfig.EnableRequestFill);
            ImGuiComponents.HelpMarker(Loc.T("Automatically fills item request window. Some requests may not be automatically filled."));
            ImGui.Checkbox(Loc.T("Automatic ESC press during cutscene (CS)"), ref C.MainConfig.EnableCutsceneEsc);
            ImGuiComponents.HelpMarker(Loc.T("Automatically presses ESC key during cutscene when cutscene is skippable. Does not skips normally unskippable cutscenes."));
            ImGui.Checkbox(Loc.T("Automatic cutscene skip confirmation (CC)"), ref C.MainConfig.EnableCutsceneSkipConfirm);
            ImGuiComponents.HelpMarker(Loc.T("Automatically confirms cutscene skips upon pressing ESC."));
            ImGui.Checkbox(Loc.T("Automatic interaction with quest-related object (IN)"), ref C.MainConfig.EnableAutoInteract);
            ImGuiComponents.HelpMarker(Loc.T("Automatically interacts with nearby quest-related NPCs and objects."));
        })

        .Section(Loc.T("Overlay"))
        .Widget(() =>
        {
            ImGui.Checkbox(Loc.T("Enable overlay when plugin is enabled"), ref C.EnableOverlay);
            if (C.EnableOverlay)
            {
                ImGui.SetNextItemWidth(100f);
                ImGui.DragFloat2(Loc.T("Overlay offset"), ref C.OverlayOffset);
            }
        })

        .Section(Loc.T("Notifications"))
        .Widget(() =>
        {
            ImGui.Checkbox(Loc.T("Disable manual plugin state change notification"), ref C.NotifyDisableManualState);
            ImGui.Checkbox(Loc.T("Disable notification upon login if character has auto-enable on"), ref C.NotifyDisableOnLogin);
            ImGui.Checkbox(Loc.T("Disable reward pick chat notification"), ref C.PickRewardSilent);
        })

        .Section(Loc.T("Reward picking order"))
        .Widget(() =>
        {
            ImGuiEx.TextWrapped(Loc.T("Please note: precision is not guaranteed. "));
            ImGuiEx.EnumOrderer("", C.PickRewardOrder);
        })

        .Section(Loc.T("Navigation"))
        .Widget(() =>
        {
            ImGui.Checkbox(Loc.T("Enabled##autointeract"), ref C.Navmesh);
            ImGuiEx.PluginAvailabilityIndicator([new("vnavmesh")]);
            ImGui.Checkbox(Loc.T("Auto-interact upon arrival"), ref C.NavmeshAutoInteract);
            ImGui.SetNextItemWidth(200f);
            var current = C.Mount == -1 ? Loc.T("Use no mount") : (C.Mount == 0 ? Loc.T("Mount roulette") : $"{Utils.GetMountName(C.Mount)}");
            if (ImGui.BeginCombo($"##mount", current))
            {
                ImGui.InputTextWithHint($"##fltr", Loc.T("Search"), ref Filter, 50);
                if (ImGui.Selectable(Loc.T("Use no mount"), C.Mount == -1)) C.Mount = -1;
                if (ImGui.Selectable(Loc.T("Mount roulette"), C.Mount == 0)) C.Mount = 0;
                foreach (var x in Svc.Data.GetExcelSheet<Mount>())
                {
                    var n = x.Singular.ExtractText();
                    if (n == "") continue;
                    if (Filter != "" && !n.Contains(Filter, StringComparison.OrdinalIgnoreCase)) continue;
                    if (C.Mount == x.RowId && ImGui.IsWindowAppearing()) ImGui.SetScrollHereY();
                    if (ImGui.Selectable($"{n}##{x.RowId}", C.Mount == x.RowId))
                    {
                        C.Mount = (int)x.RowId;
                    }
                }
                ImGui.EndCombo();
            }
            ImGui.Checkbox(Loc.T("Use sprint and peloton if possible"), ref C.UseSprintPeloton);
            ImGui.Checkbox(Loc.T("Print navigation status into chat"), ref C.NavStatusChat);
            ImGui.Checkbox(Loc.T("(very experimental) Allow flight"), ref C.EnableFlight);
            //ImGui.Checkbox($"Allow teleporting to the nearest Aetheryte to a flag", ref C.EnableTeleportToFlag);
        })

        .Draw();
    }
}
