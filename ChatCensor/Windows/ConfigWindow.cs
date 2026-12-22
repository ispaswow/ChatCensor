using System;
using System.Numerics;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;

namespace ChatCensor.Windows;

public sealed class ConfigWindow : Window, IDisposable
{
    private readonly Configuration config;

    private static readonly string[] MatchModeLabels = { "Whole word", "Contains", "Regex" };
    private static readonly string[] ActionLabels = { "Replace", "Block" };

    public ConfigWindow(Configuration config)
        : base("Chat Censor###ChatCensorConfig")
    {
        this.config = config;
        this.SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(560, 300),
            MaximumSize = new Vector2(2000, 2000),
        };
    }

    public void Dispose() { }

    public override void Draw()
    {
        var enabled = this.config.Enabled;
        if (ImGui.Checkbox("Filtering enabled", ref enabled))
        {
            this.config.Enabled = enabled;
            this.config.Save();
        }

        ImGui.SameLine();
        var notice = this.config.ShowBlockNotice;
        if (ImGui.Checkbox("Notify me when a message is blocked", ref notice))
        {
            this.config.ShowBlockNotice = notice;
            this.config.Save();
        }

        ImGui.TextWrapped(
            "Each rule looks at messages you send. \"Replace\" swaps matched text for the replacement; " +
            "\"Block\" stops the whole message from being sent. Blocking always wins over replacing.");

        ImGui.Separator();

        if (ImGui.Button("+ Add rule"))
        {
            this.config.Rules.Add(new CensorRule());
            this.config.Save();
        }

        ImGui.Spacing();
        DrawRulesTable();
    }

    private void DrawRulesTable()
    {
        const ImGuiTableFlags flags =
            ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp;

        if (!ImGui.BeginTable("##rules", 6, flags))
            return;

        ImGui.TableSetupColumn("On", ImGuiTableColumnFlags.WidthFixed, 30);
        ImGui.TableSetupColumn("Word / pattern", ImGuiTableColumnFlags.WidthStretch, 2);
        ImGui.TableSetupColumn("Match", ImGuiTableColumnFlags.WidthFixed, 110);
        ImGui.TableSetupColumn("Action", ImGuiTableColumnFlags.WidthFixed, 90);
        ImGui.TableSetupColumn("Replace with", ImGuiTableColumnFlags.WidthStretch, 2);
        ImGui.TableSetupColumn("##controls", ImGuiTableColumnFlags.WidthFixed, 60);
        ImGui.TableHeadersRow();

        CensorRule? toRemove = null;

        for (var i = 0; i < this.config.Rules.Count; i++)
        {
            var rule = this.config.Rules[i];
            ImGui.PushID(i);
            ImGui.TableNextRow();

            // Enabled
            ImGui.TableNextColumn();
            var on = rule.Enabled;
            if (ImGui.Checkbox("##on", ref on)) { rule.Enabled = on; this.config.Save(); }

            // Word
            ImGui.TableNextColumn();
            var word = rule.Word;
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputText("##word", ref word, 256)) { rule.Word = word; this.config.Save(); }

            // Match mode
            ImGui.TableNextColumn();
            var mode = (int)rule.MatchMode;
            ImGui.SetNextItemWidth(-1);
            if (EnumCombo("##mode", MatchModeLabels, ref mode))
            {
                rule.MatchMode = (MatchMode)mode;
                this.config.Save();
            }

            // Action
            ImGui.TableNextColumn();
            var action = (int)rule.Action;
            ImGui.SetNextItemWidth(-1);
            if (EnumCombo("##action", ActionLabels, ref action))
            {
                rule.Action = (RuleAction)action;
                this.config.Save();
            }

            // Replacement (only meaningful for Replace)
            ImGui.TableNextColumn();
            if (rule.Action == RuleAction.Replace)
            {
                var repl = rule.Replacement;
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputText("##repl", ref repl, 256)) { rule.Replacement = repl; this.config.Save(); }
            }
            else
            {
                ImGui.TextDisabled("(blocked)");
            }

            // Controls
            ImGui.TableNextColumn();
            var cs = rule.CaseSensitive;
            if (ImGui.Checkbox("Aa", ref cs)) { rule.CaseSensitive = cs; this.config.Save(); }
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Case sensitive");
            ImGui.SameLine();
            if (ImGui.Button("X")) toRemove = rule;
            if (ImGui.IsItemHovered()) ImGui.SetTooltip("Delete this rule");

            ImGui.PopID();
        }

        ImGui.EndTable();

        if (toRemove is not null)
        {
            this.config.Rules.Remove(toRemove);
            this.config.Save();
        }
    }

    private static bool EnumCombo(string id, string[] labels, ref int current)
    {
        if (current < 0 || current >= labels.Length) current = 0;

        var changed = false;
        if (ImGui.BeginCombo(id, labels[current]))
        {
            for (var n = 0; n < labels.Length; n++)
            {
                var isSelected = current == n;
                if (ImGui.Selectable(labels[n], isSelected))
                {
                    current = n;
                    changed = true;
                }
                if (isSelected)
                    ImGui.SetItemDefaultFocus();
            }
            ImGui.EndCombo();
        }

        return changed;
    }
}
