using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Interface.Windowing;
using ActionSheet = Lumina.Excel.Sheets.Action;

namespace UntargetableEnemyCasts.Windows;

public class CastBarWindow : Window, IDisposable
{
    private readonly Plugin plugin;
    private readonly Dictionary<uint, string> actionNameCache = new();

    public CastBarWindow(Plugin plugin)
        : base("Untargetable Enemy Casts###UntargetableEnemyCastsBars",
               ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoScrollbar |
               ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoCollapse)
    {
        this.plugin = plugin;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(260, 40),
            MaximumSize = new Vector2(900, 700),
        };
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        // Unlocked: drag the window anywhere. Locked: it stays in place,
        // and (by default) clicks pass through it to the game.
        if (plugin.Configuration.LockWindow)
        {
            Flags |= ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoBackground;
            if (plugin.Configuration.ClickThroughWhenLocked)
                Flags |= ImGuiWindowFlags.NoInputs;
            else
                Flags &= ~ImGuiWindowFlags.NoInputs;
        }
        else
        {
            Flags &= ~(ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.NoBackground);
        }
    }

    public override void Draw()
    {
        var config = plugin.Configuration;
        if (!config.Enabled)
            return;

        var casts = Plugin.ObjectTable
            .OfType<IBattleNpc>()
            .Where(npc => npc.IsCasting && npc.TotalCastTime > 0 && !npc.IsDead
                           && (!config.OnlyUntargetable || !npc.IsTargetable))
            .OrderBy(npc => Math.Max(0f, npc.TotalCastTime - npc.CurrentCastTime))
            .Take(Math.Clamp(config.MaxBars, 1, 30))
            .ToList();

        if (casts.Count == 0)
        {
            if (config.ShowIdleText)
                ImGui.TextDisabled(config.OnlyUntargetable ? "No untargetable enemy casts" : "No enemy casts");
            return;
        }

        foreach (var npc in casts)
            DrawCastBar(npc, config);
    }

    private void DrawCastBar(IBattleNpc npc, Configuration config)
    {
        var remaining = Math.Max(0f, npc.TotalCastTime - npc.CurrentCastTime);
        var fraction = Math.Clamp(npc.CurrentCastTime / npc.TotalCastTime, 0f, 1f);
        var interruptible = npc.IsCastInterruptible;

        var labelParts = new List<string>();
        if (!npc.IsTargetable)
            labelParts.Add("[Untargetable]");
        if (Plugin.TargetManager.Target?.GameObjectId == npc.GameObjectId)
            labelParts.Add("[Target]");
        else if (Plugin.TargetManager.FocusTarget?.GameObjectId == npc.GameObjectId)
            labelParts.Add("[Focus]");
        if (config.ShowEnemyName)
            labelParts.Add(npc.Name.ToString());
        if (config.ShowActionName)
            labelParts.Add(GetActionName(npc.CastActionId));
        if (interruptible)
            labelParts.Add("(interruptible)");

        if (labelParts.Count > 0)
            ImGui.TextUnformatted(string.Join(" — ", labelParts));

        var overlay = config.ShowRemainingTime ? $"{remaining:0.0}s" : string.Empty;
        var color = interruptible && config.HighlightInterruptible
            ? new Vector4(0.85f, 0.18f, 0.14f, 1f)
            : new Vector4(0.95f, 0.55f, 0.12f, 1f);

        ImGui.PushStyleColor(ImGuiCol.PlotHistogram, color);
        ImGui.ProgressBar(fraction, new Vector2(config.BarWidth, config.BarHeight), overlay);
        ImGui.PopStyleColor();
        ImGui.Spacing();
    }

    private string GetActionName(uint actionId)
    {
        if (actionNameCache.TryGetValue(actionId, out var cached))
            return cached;

        var name = Plugin.DataManager.GetExcelSheet<ActionSheet>().TryGetRow(actionId, out var row)
            ? row.Name.ToString()
            : $"Action {actionId}";
        if (string.IsNullOrWhiteSpace(name))
            name = $"Action {actionId}";

        actionNameCache[actionId] = name;
        return name;
    }
}
