using BepInEx;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using HarmonyLib;
using SmoothMaps.Adapters;

namespace SmoothMaps;

[BepInPlugin(Guid, "Smooth Maps", Version)]
[BepInDependency(ToolkitGuid, ToolkitVersion)]
public sealed class Plugin : BasePlugin
{
    private const string Guid = "com.dev.survivallog.smoothmaps";
    private const string Version = "0.1.3";

    /// <summary>Exiled's Toolkit: applies the setting as soon as it changes, and places the hook.</summary>
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string ToolkitVersion = ">=0.19.0";

    public override void Load()
    {
        var isFreezing = Config.Bind("Maps", "FreezeWorldBehindMaps", true,
            "When true, the world behind the explore map and the contact map is drawn at a lower rate, the same as behind the bag, the stove and the game's other screens. This keeps the map smooth on a busy graphics card. Set it to false to draw the world at full rate behind the maps again.\n" +
            "设为 true 时，探索地图和联络地图背后的世界会以较低的频率绘制，和背包、灶台等游戏其他界面背后一样。这样在显卡负载较高时地图也能保持流畅。设为 false 则恢复为在地图背后全速绘制世界。");

        MapTicker.Log = message => Log.LogInfo(message);
        LiveSettings.Watch(isFreezing, isOn =>
        {
            if (MapTicker.IsEnabled != isOn) Log.LogInfo($"FreezeWorldBehindMaps = {isOn}");
            MapTicker.IsEnabled = isOn;
        });
        MapTicker.Use(AddComponent<MapTicker>());
        MapOpenHook.Apply(new PatchKit(new Harmony(Guid), WriteHookLine));
        Log.LogInfo($"Smooth Maps {Version} started (FreezeWorldBehindMaps = {isFreezing.Value})");
    }

    // A hook that could not go in is an error, so the Mod Manager shows the mod may need an update.
    private void WriteHookLine(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogInfo(message);
    }
}
