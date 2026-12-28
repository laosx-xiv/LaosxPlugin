using System;
using Dalamud.Configuration;

namespace UntargetableEnemyCasts;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public bool Enabled { get; set; } = true;
    // Main use case: show cast bars for enemies that became untargetable,
    // whose cast bar the game UI no longer shows.
    public bool OnlyUntargetable { get; set; } = true;
    public bool LockWindow { get; set; } = false;
    // When locked, clicks pass through the cast bars to the game.
    public bool ClickThroughWhenLocked { get; set; } = true;
    public bool IsConfigWindowMovable { get; set; } = true;
    public bool ShowEnemyName { get; set; } = true;
    public bool ShowActionName { get; set; } = true;
    public bool ShowRemainingTime { get; set; } = true;
    public bool HighlightInterruptible { get; set; } = true;
    public bool ShowIdleText { get; set; } = false;
    public int MaxBars { get; set; } = 8;
    public float BarWidth { get; set; } = 380f;
    public float BarHeight { get; set; } = 22f;
    public float FontScale { get; set; } = 1f;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
