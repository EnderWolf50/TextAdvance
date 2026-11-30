namespace TextAdvance.Gui
{
    public static class TabSplatoon
    {
        public static void Draw()
        {
            ImGuiEx.TextWrapped(Loc.T("These functions require Splatoon plugin installed and enabled."));
            if (Svc.PluginInterface.InstalledPlugins.TryGetFirst(x => x.InternalName == "Splatoon", out var plugin))
            {
                if (plugin.IsLoaded)
                {
                    ImGuiEx.TextWrapped(EColor.Green, Loc.F("You have Splatoon v{0} installed and enabled.", plugin.Version));
                }
                else
                {
                    ImGuiEx.TextWrapped(EColor.Red, Loc.F("You have Splatoon v{0} installed but not enabled.", plugin.Version));
                }
            }
            else
            {
                ImGuiEx.TextWrapped(EColor.Red, Loc.T("You do not have Splatoon installed."));
                if (ImGui.Button(Loc.T("Get Splatoon"))) ShellStart("https://puni.sh/plugin/Splatoon");
            }
            ImGui.Checkbox(Loc.T("Display quest target indicators"), ref C.MainConfig.QTIQuestEnabled);
            ImGui.ColorEdit4(Loc.T("Quest target indicator color"), ref C.MainConfig.QTIQuestColor, ImGuiColorEditFlags.NoInputs);
            ImGui.Checkbox(Loc.T("Quest target indicator tether"), ref C.MainConfig.QTIQuestTether);
            ImGuiEx.SetNextItemWidthScaled(60f);
            ImGui.DragFloat(Loc.T("Quest target indicator thickness"), ref C.MainConfig.QTIQuestThickness, 0.02f, 1f, 10f);
            ImGui.Separator();
            ImGui.Checkbox(Loc.T("Enable event object finder"), ref C.EObjFinder);
            ImGui.Checkbox(Loc.T("Enable event NPC finder"), ref C.ENpcFinder);
            ImGuiEx.SetNextItemWidthScaled(150f);
            ImGuiEx.EnumCombo(Loc.T("Display only while holding key"), ref C.FinderKey);
        }
    }
}
