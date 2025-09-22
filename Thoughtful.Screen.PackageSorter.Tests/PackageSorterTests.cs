namespace Thoughtful.Screen.PackageSorter.Tests;

using System;
using Xunit;

public class PackageSorterTests
{
    [Theory]
    [InlineData(80, 80, 149, 19)]
    [InlineData(1,   1,   1, 1)] // volume < 1_000_000
    public void Sort_StandardCases_ReturnsSTANDARD(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("STANDARD", actual);
    }

    [Theory]
    [InlineData(150, 1,   1,   1)]
    [InlineData(1,   150, 1,   1)]
    [InlineData(1,   1,   150, 1)]
    public void Sort_BulkyByDimensionOnly_ReturnsSPECIAL(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("SPECIAL", actual);
    }

    [Theory]
    [InlineData(100, 100, 100, 1)]   // volume = 1_000_000
    [InlineData(200,  50, 100, 1)]   // volume = 1_000_000
    public void Sort_BulkyByVolumeOnly_ReturnsSPECIAL(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("SPECIAL", actual);
    }

    [Theory]
    [InlineData(1, 1, 1, 20)]
    [InlineData(80, 80, 149, 20)]
    public void Sort_HeavyOnly_ReturnsSPECIAL(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("SPECIAL", actual);
    }

    [Theory]
    [InlineData(150, 1,   1,   20)]   // bulky by dimension + heavy
    [InlineData(100, 100, 100, 20)]   // bulky by volume + heavy
    public void Sort_BothBulkyAndHeavy_ReturnsREJECTED(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("REJECTED", actual);
    }

    [Theory]
    [InlineData(null, 10L,   10L,   10L)]
    [InlineData(10L,   null, 10L,   10L)]
    [InlineData(10L,   10L,   null, 10L)]
    [InlineData(10L,   10L,   10L,   null)]
    public void Sort_NullInputs_ReturnsREJECTED(long? w, long? h, long? l, long? m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("REJECTED", actual);
    }

    [Theory]
    [InlineData(0,    10,  10,  10)]
    [InlineData(-1,   10,  10,  10)]
    [InlineData(10,   0,   10,  10)]
    [InlineData(10,   10,  0,   10)]
    [InlineData(10,   10,  10,  0)]
    [InlineData(10,   10,  10, -5)]
    public void Sort_NonPositiveInputs_ReturnsREJECTED(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("REJECTED", actual);
    }

    [Theory]
    [InlineData(150, 80, 80, 19)]  // bulky edge, not heavy
    [InlineData(1, 1, 1, 20)]  // not bulky, heavy
    public void Sort_ThresholdEdges_ReturnsSPECIAL(long w, long h, long l, long m)
    {
        var actual = Sorter.Sort(w, h, l, m);
        Assert.Equal("SPECIAL", actual);
    }

    [Fact]
    public void Sort_VolumeMultiplicationOverflow_TreatedAsBulky_ReturnsSPECIAL()
    {
        const long w = long.MaxValue / 2;
        const long h = long.MaxValue / 2;
        const long l = 3;
        var actual = Sorter.Sort(w, h, l, 1);
        Assert.Equal("SPECIAL", actual);
    }
}
