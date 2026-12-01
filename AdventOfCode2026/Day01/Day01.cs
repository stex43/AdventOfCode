using FluentAssertions;
using NUnit.Framework;

namespace AdventOfCode2026.Day01;

[TestFixture]
public sealed class Day01 : Solver
{
    public Day01() 
        : base(nameof(Day01).Substring(3, 2))
    {
    }
    
    [Test]
    public void Part1()
    {
        using var streamReader = this.GetStreamReader();

        var counters = new Dictionary<ulong, ulong>();
        while (!streamReader.EndOfStream)
        {
            var line = streamReader.ReadLine();
            var number = ulong.Parse(line!);

            if (counters.ContainsKey(number))
            {
                counters[number]++;
                continue;
            }

            counters[number] = 0;
        }
        
        var mostCommon = counters.OrderByDescending(x => x.Value).Take(3).ToArray();
        var result = mostCommon[0].Key * mostCommon[1].Key * mostCommon[2].Key;
        result.Should().Be(112105312);
    }
    
    [Test]
    public void Part2()
    {
        using var streamReader = this.GetStreamReader();

        var counters = new Dictionary<ulong, ulong>();
        while (!streamReader.EndOfStream)
        {
            var line = streamReader.ReadLine();
            var number = ulong.Parse(line!);

            if (counters.ContainsKey(number))
            {
                counters[number]++;
                continue;
            }

            counters[number] = 0;
        }
        
        var mostCommon = counters.OrderBy(x => x.Value).Take(3).ToArray();
        var result = mostCommon[0].Key * mostCommon[1].Key * mostCommon[2].Key;
        result.Should().Be(142554384);
    }
}