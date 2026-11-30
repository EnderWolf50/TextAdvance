using Dalamud.Interface.Components;

namespace TextAdvance.Gui;

internal static class TabTerritory
{
    private static uint SelectedKey = uint.MaxValue;
    private static bool OnlyModded = false;
    private static string Filter = string.Empty;
    internal static void Draw()
    {
        ImGui.Checkbox(Loc.T("Global enable overrides local settings"), ref C.GlobalOverridesLocal);
        ImGuiEx.TextWrapped(Loc.T("If this checkbox is checked, when enabling plugin with /at command per area settings will become irrelevant ") +
            Loc.T("and global settings will be used.\nOtherwise per area settings will always be used, regardless of plugin's global state."));
        ImGuiEx.Text(Loc.T("Current plugin state: globally "));
        ImGui.SameLine(0, 0);
        ImGuiEx.Text(P.Enabled ? ImGuiColors.ParsedGreen : ImGuiColors.DalamudRed, P.Enabled ? Loc.T("enabled") : Loc.T("disabled"));
        ImGui.SameLine(0, 0);
        ImGuiEx.Text(Loc.T(", locally "));
        ImGui.SameLine(0, 0);
        ImGuiEx.Text(P.IsTerritoryEnabled() ? ImGuiColors.ParsedGreen : ImGuiColors.DalamudRed, P.IsTerritoryEnabled() ? Loc.T("enabled") : Loc.T("disabled"));
        ImGuiEx.SetNextItemFullWidth();
        if (ImGui.BeginCombo("##terrselect", P.TerritoryNames.TryGetValue(SelectedKey, out var selected) ? selected : Loc.T("Select an area...")))
        {
            ImGui.SetNextItemWidth(200f);
            ImGui.InputTextWithHint("##selectflts", Loc.T("Filter"), ref Filter, 50);
            ImGui.SameLine();
            ImGui.Checkbox(Loc.T("Only modified"), ref OnlyModded);
            if (P.TerritoryNames.TryGetValue(Svc.ClientState.TerritoryType, out var current) && ImGui.Selectable(Loc.F("Current: {0}", current)))
            {
                SelectedKey = Svc.ClientState.TerritoryType;
            }
            ImGui.Separator();
            foreach (var x in P.TerritoryNames)
            {
                if (Filter != string.Empty && !x.Value.Contains(Filter, StringComparison.OrdinalIgnoreCase)) continue;
                if (OnlyModded && !C.TerritoryConditions.ContainsKey(x.Key)) continue;
                if (ImGui.Selectable(x.Value, C.TerritoryConditions.ContainsKey(x.Key)))
                {
                    SelectedKey = x.Key;
                }
                if (ImGui.IsWindowAppearing() && SelectedKey == x.Key)
                {
                    ImGui.SetScrollHereY();
                }
            }
            ImGui.EndCombo();
        }
        if (P.TerritoryNames.ContainsKey(SelectedKey))
        {
            if (C.TerritoryConditions.TryGetValue(SelectedKey, out var settings))
            {
                if (ImGui.Button(Loc.T("Remove custom settings")))
                {
                    C.TerritoryConditions.Remove(SelectedKey);
                }
                ImGui.Checkbox(Loc.T("Automatic quest accept"), ref settings.EnableQuestAccept);
                ImGui.Checkbox(Loc.T("Automatic quest complete"), ref settings.EnableQuestComplete);
                ImGui.Checkbox(Loc.T("Automatic reward pick (RP) (BETA)"), ref settings.EnableRewardPick);
                ImGui.Checkbox(Loc.T("Automatic talk skip"), ref settings.EnableTalkSkip);
                ImGui.Checkbox(Loc.T("Semi-automatic request handin"), ref settings.EnableRequestHandin);
                ImGui.Checkbox(Loc.T("Automatic request fill (RF) (NEW!)"), ref settings.EnableRequestFill);
                ImGui.Checkbox(Loc.T("Automatic ESC press during cutscene"), ref settings.EnableCutsceneEsc);
                ImGui.Checkbox(Loc.T("Automatic cutscene skip confirmation"), ref settings.EnableCutsceneSkipConfirm);
                ImGui.Checkbox(Loc.T("Automatic interaction with quest-related object (IN)"), ref settings.EnableAutoInteract);
                ImGuiComponents.HelpMarker(Loc.T("Automatically interacts with nearby quest-related NPCs and objects."));
                ImGui.Separator();
                ImGui.Checkbox(Loc.T("Display quest target indicators"), ref settings.QTIQuestEnabled);
                ImGui.ColorEdit4(Loc.T("Quest target indicator color"), ref settings.QTIQuestColor, ImGuiColorEditFlags.NoInputs);
                ImGui.Checkbox(Loc.T("Quest target indicator tether"), ref settings.QTIQuestTether);
                ImGui.SetNextItemWidth(60f);
                ImGui.DragFloat(Loc.T("Quest target indicator thickness"), ref settings.QTIQuestThickness, 0.02f, 1f, 10f);
            }
            else
            {
                ImGuiEx.Text(Loc.T("No custom settings are present for this area."));
                if (ImGui.Button(Loc.T("Create custom settings")))
                {
                    C.TerritoryConditions[SelectedKey] = new();
                }
            }
        }
    }
}
