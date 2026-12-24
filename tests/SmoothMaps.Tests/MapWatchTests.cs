using SmoothMaps.Core;
using Xunit;

namespace SmoothMaps.Tests;

public class MapWatchTests
{
    // With no map open nothing may run every frame: the ticker has to put itself to sleep.
    [Fact]
    public void Nothing_runs_while_no_map_is_open()
    {
        var watch = new MapWatch();

        Assert.True(watch.Wake());
        Assert.True(watch.HasQueueChanged(4));
        Assert.False(watch.Note(false));
        Assert.False(watch.ShouldRun);
    }

    [Fact]
    public void The_ticker_runs_while_a_map_is_open()
    {
        var watch = new MapWatch();

        watch.Wake();
        watch.HasQueueChanged(4);

        Assert.True(watch.Note(true));
        Assert.True(watch.ShouldRun);
    }

    [Fact]
    public void The_ticker_stops_once_the_map_closes()
    {
        var watch = new MapWatch();
        watch.Note(true);

        Assert.True(watch.Note(false));
        Assert.False(watch.ShouldRun);
    }

    [Fact]
    public void The_screens_are_read_again_only_when_the_queue_version_moves()
    {
        var watch = new MapWatch();

        Assert.True(watch.HasQueueChanged(4));
        Assert.False(watch.HasQueueChanged(4));
        Assert.True(watch.HasQueueChanged(5));
    }

    // The map opens on a version the ticker may already have seen, so waking must force a fresh read.
    [Fact]
    public void Waking_reads_the_screens_again_even_on_a_seen_version()
    {
        var watch = new MapWatch();
        watch.HasQueueChanged(4);

        watch.Wake();

        Assert.True(watch.HasQueueChanged(4));
    }

    [Fact]
    public void A_map_that_is_still_open_is_not_reported_again()
    {
        var watch = new MapWatch();
        watch.Note(true);

        Assert.False(watch.Note(true));
    }

    // A ticker that keeps failing is stopped for good: opening the map again must not start it.
    [Fact]
    public void A_ticker_stopped_by_failures_stays_stopped()
    {
        var watch = new MapWatch();
        watch.Note(true);

        for (var i = 0; i < MapWatch.MaxFailures; i++) Assert.True(watch.Fail());

        Assert.False(watch.ShouldRun);
        Assert.False(watch.Wake());
    }

    [Fact]
    public void Failures_past_the_limit_are_not_logged()
    {
        var watch = new MapWatch();

        for (var i = 0; i < MapWatch.MaxFailures; i++) watch.Fail();

        Assert.False(watch.Fail());
    }

    [Fact]
    public void A_few_failures_do_not_stop_the_ticker()
    {
        var watch = new MapWatch();
        watch.Note(true);

        watch.Fail();

        Assert.True(watch.ShouldRun);
        Assert.True(watch.Wake());
    }
}
