using System.Text;
using FluentAssertions;
using NUnit.Framework;

namespace AdventOfCode2026.Day04;

[TestFixture]
public sealed class Day04 : Solver
{
    public Day04() 
        : base(nameof(Day04).Substring(3, 2))
    {
    }
    
    [Test]
    public void Part1()
    {
        using var streamReader = this.GetStreamReader();

        var result = 0;
        while (!streamReader.EndOfStream)
        {
            var line = streamReader.ReadLine()!;
            var colors = line.ToHashSet();
            
            if (colors.Count == 1 || (colors.Count == 2 && colors.Contains('?')))
            {
                result += 1;
                continue;
            }

            for (var i = 2; i <= line.Length; i++)
            {
                var flag = true;
                for (var j = 0; j < i && flag; j++)
                {
                    var k = j;
                    var origin = line[j];
                    while (true)
                    {
                        if (k < line.Length)
                        {
                            if (origin != line[k])
                            {
                                if (origin == '?')
                                {
                                    origin = line[k];
                                    k += i;
                                    continue;
                                }

                                if (line[k] == '?')
                                {
                                    k += i;
                                    continue;
                                }
                                
                                flag = false;
                                break;
                            }
                            
                            k += i;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                if (flag)
                {
                    result += i;
                    break;
                }
            }
        }
        
        result.Should().Be(7835);
    }
    
    [Test]
    public void Part2()
    {
        using var streamReader = this.GetStreamReader();

        var barcodeBuilder = new StringBuilder();
        while (!streamReader.EndOfStream)
        {
            var line = streamReader.ReadLine();
            barcodeBuilder.Append(line);
        }

        var barcode = barcodeBuilder.ToString();
        barcodeBuilder.Clear();

        var result = 0;
        for (var i = 2; i <= barcode.Length; i++)
        {
            var flag = true;
            for (var j = 0; j < i && flag; j++)
            {
                var k = j;
                var origin = barcode[j];
                while (true)
                {
                    if (k < barcode.Length)
                    {
                        if (origin != barcode[k])
                        {
                            if (origin == '?')
                            {
                                origin = barcode[k];
                                k += i;
                                continue;
                            }

                            if (barcode[k] == '?')
                            {
                                k += i;
                                continue;
                            }
                                
                            flag = false;
                            break;
                        }
                            
                        k += i;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            if (flag)
            {
                result = i;
                break;
            }
        }

        result.Should().Be(1832);
    }
}