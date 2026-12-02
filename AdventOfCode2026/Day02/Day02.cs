using FluentAssertions;
using NUnit.Framework;

namespace AdventOfCode2026.Day02;

[TestFixture]
public sealed class Day02 : Solver
{
    public Day02() : base(nameof(Day02).Substring(3, 2))
    {
    }

    private static string WaypointsOrder = "roygbv";
    
    [Test]
    public void Part1()
    {
        using var streamReader = this.GetStreamReader();

        var line = streamReader.ReadLine();
        var currentPointIndex = 0;
        uint distance = 0;
        foreach (var nextPoint in line!)
        {
            var nextPointIndex = WaypointsOrder.IndexOf(nextPoint);

            distance += GetDistance(currentPointIndex, nextPointIndex);
            currentPointIndex = nextPointIndex;
        }
        
        Console.WriteLine(distance);
        distance.Should().Be(3600);
    }
    
    [Test]
    public void Part2()
    {
        using var streamReader = this.GetStreamReader();

        var line = streamReader.ReadLine();

        var availablePoints = new Dictionary<int, int>();
        foreach (var point in line!)
        {
            var pointIndex = WaypointsOrder.IndexOf(point);
            availablePoints.TryAdd(pointIndex, 0);
            availablePoints[pointIndex]++;
        }

        for (var i = 0; i < WaypointsOrder.Length; i++)
        {
            availablePoints.TryAdd(i, 0);
        }
        
        var currentPointIndex = 0;
        uint distance = 0;
        for (var i = 0; i < line.Length; i++)
        {
            var candidates = new List<int>(WaypointsOrder.Length);
            for (var j = currentPointIndex; j >= 0; j--)
            {
                candidates.Add(j);
            }

            for (var j = WaypointsOrder.Length - 1; j > currentPointIndex; j--)
            {
                candidates.Add(j);
            }

            foreach (var candidate in candidates)
            {
                if (availablePoints[candidate] > 0)
                {
                    distance += GetDistance(currentPointIndex, candidate);
                    availablePoints[candidate]--;
                    currentPointIndex = candidate;
                    break;
                }
            }
        }
        
        Console.WriteLine(distance);
        distance.Should().Be(5911);
    }

    private static uint GetDistance(int currentPointIndex, int nextPointIndex)
    {
        var distance = (uint)(nextPointIndex - currentPointIndex);
        
        if (currentPointIndex >= nextPointIndex)
        {
            distance += (uint)WaypointsOrder.Length;
        }

        return distance;
    }
}