using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate.ReduxUI;

namespace SmoothMaps.Adapters;

/// <summary>
/// Wakes the map ticker when the explore map or the contact map opens. The game opens a web screen in
/// UIViewLayer.OpenUIList: it adds the page to its open screens, bumps the queue version, then calls the page's
/// OnBindView, every time the screen opens.
/// </summary>
internal static class MapOpenHook
{
    private static PatchKit? _hooks;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        hooks.Patch(typeof(MapOpenHook), typeof(WebUI_ExploreMap), "OnBindView", postfix: nameof(Postfix),
            consequence: "the world behind the maps is drawn at full rate while time runs");
    }

    private static void Postfix()
    {
        try
        {
            MapTicker.Wake();
        }
        catch (Exception e)
        {
            _hooks?.Fail("waking the map check", e);
        }
    }
}
