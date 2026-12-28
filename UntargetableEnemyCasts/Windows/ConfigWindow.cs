using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace UntargetableEnemyCasts.Windows;

public class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    public ConfigWindow(Plugin plugin)
        : base("Untargetable Enemy Casts Settings###UntargetableEnemyCastsConfig")
    {
        Flags = ImGuiWindowFlags.NoCollapse;
        Size = new Vector2(360, 360);
        SizeCondition = ImGuiCond.FirstUseEver;
        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        if (configuration.IsConfigWindowMovable)
            Flags &= ~ImGuiWindowFlags.NoMove;
        else
            Flags |= ImGuiWindowFlags.NoMove;
    }

    public override void Draw()
    {
        var changed = false;

        var enabled = configuration.Enabled;
        if (ImGui.Checkbox("Enabled", ref enabled)) { configuration.Enabled = enabled; changed = true; }

        var onlyUntargetable = configuration.OnlyUntargetable;
        if (ImGui.Checkbox("Only untargetable enemies", ref onlyUntargetable)) { configuration.OnlyUntargetable = onlyUntargetable; changed = true; }
        ImGui.TextDisabled("On: only enemies you cannot target (their cast bar is hidden by the game).");
        ImGui.TextDisabled("Off: every casting enemy.");

        var lockWindow = configuration.LockWindow;
        if (ImGui.Checkbox("Lock cast bar window", ref lockWindow)) { configuration.LockWindow = lockWindow; changed = true; }

        var clickThrough = configuration.ClickThroughWhenLocked;
        if (ImGui.Checkbox("Click-through when locked", ref clickThrough)) { configuration.ClickThroughWhenLocked = clickThrough; changed = true; }
        ImGui.TextDisabled("Unlocked: drag the cast bars to position them.");
        ImGui.TextDisabled("Locked: they stay in place and clicks pass through to the game.");
        ImGui.TextDisabled("Use /uecastsconfig to reopen these settings.");

        var showEnemy = configuration.ShowEnemyName;
        if (ImGui.Checkbox("Show enemy name", ref showEnemy)) { configuration.ShowEnemyName = showEnemy; changed = true; }

        var showAction = configuration.ShowActionName;
        if (ImGui.Checkbox("Show action name", ref showAction)) { configuration.ShowActionName = showAction; changed = true; }

        var showRemaining = configuration.ShowRemainingTime;
        if (ImGui.Checkbox("Show remaining time", ref showRemaining)) { configuration.ShowRemainingTime = showRemaining; changed = true; }

        var highlight = configuration.HighlightInterruptible;
        if (ImGui.Checkbox("Highlight interruptible casts in red", ref highlight)) { configuration.HighlightInterruptible = highlight; changed = true; }

        var idle = configuration.ShowIdleText;
        if (ImGui.Checkbox("Show text when no enemy is casting", ref idle)) { configuration.ShowIdleText = idle; changed = true; }

        var maxBars = configuration.MaxBars;
        if (ImGui.SliderInt("Maximum bars", ref maxBars, 1, 30)) { configuration.MaxBars = maxBars; changed = true; }

        var width = configuration.BarWidth;
        if (ImGui.SliderFloat("Bar width", ref width, 120f, 1000f, "%.0f")) { configuration.BarWidth = width; changed = true; }

        var height = configuration.BarHeight;
        if (ImGui.SliderFloat("Bar height", ref height, 8f, 80f, "%.0f")) { configuration.BarHeight = height; changed = true; }

        var fontScale = configuration.FontScale;
        if (ImGui.SliderFloat("Font size", ref fontScale, 0.5f, 3f, "%.2f")) { configuration.FontScale = fontScale; changed = true; }

        if (changed)
            configuration.Save();
    }
}
