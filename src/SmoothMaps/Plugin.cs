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
    private const string Version = "0.1.4";

    /// <summary>Exiled's Toolkit: applies the setting as soon as it changes, and places the hook.</summary>
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string ToolkitVersion = ">=0.19.0";

    public override void Load()
    {
        var isFreezing = Config.Bind("Maps", "FreezeWorldBehindMaps", true,
            "When true, the world behind the explore map and the contact map stays a still picture, even when another mod keeps time running there. The game does the same behind the bag, the stove and most other screens. This keeps the map smooth on a busy graphics card. Set it to false to draw the world at full rate behind the maps while time runs.\n" +
            "设为 true 时，即使其他模组让时间在地图界面继续走，探索地图和联络地图背后的世界也保持为静止画面，和游戏在背包、灶台等大多数界面背后的做法一样。这样在显卡负载较高时地图也能保持流畅。设为 false 时，只要时间在走，地图背后的世界就全速绘制。");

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
