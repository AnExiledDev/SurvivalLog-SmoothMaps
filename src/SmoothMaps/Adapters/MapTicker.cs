using System;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Show;
using GameCore.HotUpdate.ReduxUI;
using Il2CppInterop.Runtime;
using SmoothMaps.Core;
using UnityEngine;

namespace SmoothMaps.Adapters;

/// <summary>
/// While a map screen is open, makes the game treat it like its other panels, so the world behind it stays a still
/// picture when time runs. It sleeps (disabled, so Unity never calls
/// it) until <see cref="MapOpenHook"/> wakes it as a map opens, and puts itself back to sleep once the map is closed.
/// While awake it runs every frame for two reasons. The frame timings in the log need every frame, and no event gives
/// them. And the game bumps its UI queue version with plain field writes from several places (opening and closing any
/// screen), with no single method to hook, so a frame that is already running checks the version instead.
/// </summary>
public sealed class MapTicker : MonoBehaviour
{
    internal static bool IsEnabled = true;
    internal static Action<string> Log = _ => { };
    private static Il2CppSystem.Type? _mapScreen;
    private static MapTicker? _instance;
    private readonly MapWatch _watch = new();
    private MapVisit? _visit;
    private bool _isHolding;

    public MapTicker(IntPtr pointer) : base(pointer)
    {
    }

    private static Il2CppSystem.Type MapScreen => _mapScreen ??= Il2CppType.Of<WebUI_ExploreMap>();

    /// <summary>Keeps the ticker and puts it to sleep until a map opens.</summary>
    internal static void Use(MapTicker ticker)
    {
        _instance = ticker;
        ticker.enabled = false;
    }

    /// <summary>A map just opened: runs the ticker from the next frame on.</summary>
    internal static void Wake()
    {
        if (_instance is { } ticker && ticker._watch.Wake()) ticker.enabled = true;
    }

    private void Update()
    {
        try
        {
            Tick();
        }
        catch (Exception e)
        {
            if (_watch.Fail()) Log($"map check failed: {e.GetType().Name}: {e.Message}");
        }

        if (!_watch.ShouldRun) enabled = false;
    }

    private void Tick()
    {
        var version = UIViewLayer.ShowQueueVersion;

        if (_watch.HasQueueChanged(version)) NoteMapOpen(IsMapOpen());

        if (!_watch.IsMapOpen) return;

        if (FreezeHold.ShouldRelease(IsEnabled, _isHolding))
        {
            _isHolding = false;
            ContainerTabHotKey.s_cachedQueueVersion = FreezeHold.StaleVersion(version);
            Log("FreezeWorldBehindMaps turned off: the world behind the map is drawn at full rate again");
        }

        if (FreezeHold.ShouldHold(IsEnabled, _watch.IsMapOpen, ContainerTabHotKey.s_cachedAnyPanelOpen, ContainerTabHotKey.s_cachedQueueVersion, version))
        {
            ContainerTabHotKey.s_cachedQueueVersion = version;
            ContainerTabHotKey.s_cachedAnyPanelOpen = true;
            _isHolding = true;
        }

        _visit?.Add(Time.unscaledDeltaTime, IsWorldFrozen(), Application.isFocused);
    }

    private void NoteMapOpen(bool isOpen)
    {
        if (!_watch.Note(isOpen)) return;

        _isHolding = false;
        if (isOpen)
        {
            _visit = new MapVisit();
            Log($"map opened (freeze the world behind it: {(IsEnabled ? "on" : "off")})");
        }
        else
        {
            Log($"map closed: {_visit?.Summary() ?? "no frames"}");
            _visit = null;
        }
    }

    private static bool IsMapOpen() =>
        BaseSingleton<ReduxUISystem>.IsInstanceCreated && BaseSingleton<ReduxUISystem>.Instance.IsUIActive(MapScreen);

    private static bool IsWorldFrozen() =>
        BaseSingleton<BattleShowWorld>.IsInstanceCreated && BaseSingleton<BattleShowWorld>.Instance._CameraManager is { } camera && camera._isRenderFrozen;
}
