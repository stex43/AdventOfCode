using Common;
using FluentAssertions;
using NUnit.Framework;

namespace AdventOfCode2026.Day03;

[TestFixture]
public sealed class Day03 : Solver
{
    public Day03() 
        : base(nameof(Day03).Substring(3, 2))
    {
    }
    
    [Test]
    public void Part1()
    {
        using var streamReader = this.GetStreamReader();
        var forest = Arrays.ReadSharpDotArray(streamReader);

        var result = 0;
        for (var row = 0; row < forest.Count; row++)
        {
            for (var column = 0; column < forest[row].Count; column++)
            {
                var forestPoint = forest[row][column];
                if (forestPoint == 0)
                {
                    continue;
                }

                for (var column2 = column + 1; column2 < forest[row].Count; column2++)
                {
                    if (forest[row][column2] == 0)
                    {
                        continue;
                    }
                    
                    var squareSize = column2 - column;
                    if (row + squareSize >= forest.Count)
                    {
                        break;
                    }
                    
                    if (forest[row + squareSize][column] + forest[row + squareSize][column2] == 2)
                    {
                        result++;
                    }
                }
            }
        }

        result.Should().Be(331);
    }
    
    [Test]
    public void Part2()
    {
        using var streamReader = this.GetStreamReader();
        var forest = Arrays.ReadSharpDotArray(streamReader);

        var result = 0;
        for (var row = 0; row < forest.Count; row++)
        {
            for (var column = 0; column < forest[row].Count; column++)
            {
                var forestPoint = forest[row][column];
                if (forestPoint == 0)
                {
                    continue;
                }

                // normal 
                for (var column2 = column + 1; column2 < forest[row].Count; column2++)
                {
                    if (forest[row][column2] == 0)
                    {
                        continue;
                    }
                    
                    var squareSize = column2 - column;
                    if (row + squareSize >= forest.Count)
                    {
                        break;
                    }
                    
                    if (forest[row + squareSize][column] + forest[row + squareSize][column2] == 2)
                    {
                        result++;
                    }
                }
                
                // rotated
                for (var row2 = row + 1; row2 < forest.Count; row2++)
                {
                    for (var column2 = 0; column2 < column; column2++)
                    {
                        if (forest[row2][column2] == 0)
                        {
                            continue;
                        }
                    
                        var height = row2 - row;
                        var width = column - column2;
                        if (row2 + width >= forest.Count || column + height >= forest[row].Count)
                        {
                            continue;
                        }
                        
                        if (forest[row2 + width][column2 + height] + forest[row + width][column + height] == 2)
                        {
                            result++;
                        }
                    }
                }
            }
        }

        result.Should().Be(1369);
    }
}