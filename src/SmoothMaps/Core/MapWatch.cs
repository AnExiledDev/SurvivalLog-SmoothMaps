namespace SmoothMaps.Core;

/// <summary>
/// When the map ticker runs. Opening a map wakes it, and it stops itself on the first frame it finds no map open, so
/// nothing runs while the maps are closed. A ticker stopped by repeated failures stays stopped.
/// </summary>
public sealed class MapWatch
{
    public const int MaxFailures = 3;

    // The game's queue version starts at 0 and only counts up, so this never matches a real one.
    private const int Unseen = int.MinValue;

    private int _seenVersion = Unseen;
    private int _failures;

    public bool IsMapOpen { get; private set; }

    public bool IsBroken => _failures >= MaxFailures;

    /// <summary>The ticker keeps running only while a map is open.</summary>
    public bool ShouldRun => IsMapOpen && !IsBroken;

    /// <summary>A map just opened. Makes the next frame read the screens again. True when the ticker should start.</summary>
    public bool Wake()
    {
        _seenVersion = Unseen;

        return !IsBroken;
    }

    /// <summary>True when the game's queue version moved since the last look, so which screens are open must be read again.</summary>
    public bool HasQueueChanged(int queueVersion)
    {
        if (queueVersion == _seenVersion) return false;

        _seenVersion = queueVersion;

        return true;
    }

    /// <summary>Records whether a map is open. True when that changed.</summary>
    public bool Note(bool isMapOpen)
    {
        if (isMapOpen == IsMapOpen) return false;

        IsMapOpen = isMapOpen;

        return true;
    }

    /// <summary>Counts a failed frame. True while the failure should still be logged.</summary>
    public bool Fail() => ++_failures <= MaxFailures;
}
