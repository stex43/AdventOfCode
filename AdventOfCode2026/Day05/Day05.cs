using System.Text;
using FluentAssertions;
using Microsoft.VisualBasic;
using NUnit.Framework;

namespace AdventOfCode2026.Day05;

[TestFixture]
public sealed class Day05 : Solver
{
    public Day05() 
        : base(nameof(Day05).Substring(3, 2))
    {
    }
    
    [Test]
    public void Part1()
    {
        using var streamReader = this.GetStreamReader();
        var line = streamReader.ReadLine()!;
        
        var buttons = ParseButtons(line);

        var displayedValue = 0;
        var possibleDisplayedValues = new HashSet<int>();
        foreach (var firstButton in buttons)
        {
            displayedValue = firstButton.Push(displayedValue);
            
            possibleDisplayedValues.Add(displayedValue);
            displayedValue = 0;
            
            
            foreach (var secondButton in buttons)
            {
                displayedValue = firstButton.Push(displayedValue);
                displayedValue = secondButton.Push(displayedValue);
                
                possibleDisplayedValues.Add(displayedValue);
                displayedValue = 0;
                
                foreach (var thirdButton in buttons)
                {
                    displayedValue = firstButton.Push(displayedValue);
                    displayedValue = secondButton.Push(displayedValue);
                    displayedValue = thirdButton.Push(displayedValue);

                    possibleDisplayedValues.Add(displayedValue);
                    displayedValue = 0;
                }
            }
        }
        
        var result = possibleDisplayedValues.Sum();
        result.Should().Be(27045);
    }
    
    [Test]
    public void Part2()
    {        
        using var streamReader = this.GetStreamReader();
        var line = streamReader.ReadLine()!;
        
        var buttons = ParseButtons(line);

        var displayedValue = 0;
        var possibleDisplayedValues = new HashSet<int>();
        PushButtons(buttons, displayedValue, possibleDisplayedValues);
        
        var result = possibleDisplayedValues.Sum();
        result.Should().Be(40365486);
    }
    
    private interface IButton
    {
        int Push(int input);
    }
    
    private sealed class AppendButton(int appendix) : IButton
    {
        public int Push(int input)
        {
            if (input == 0)
            {
                return appendix;
            }
            
            var inputString = input.ToString();
            return inputString.Length == 4 ? int.Parse(inputString) : int.Parse(inputString + appendix);
        }
    }
    
    private sealed class MultiplyButton(int multiplier) : IButton
    {
        public int Push(int input)
        {
            var result = input * multiplier;
            return result > 9999 ? input : result;
        }
    }
    
    private sealed class DivideButton(int divider) : IButton
    {
        public int Push(int input)
        {
            return input / divider;
        }
    }
    
    private sealed class ReplaceButton(char replaceWhat, char replaceTo) : IButton
    {
        public int Push(int input)
        {
            var inputString = input.ToString();
            return int.Parse(inputString.Replace(replaceWhat, replaceTo));
        }
    }
    
    private sealed class OctalButton : IButton
    {
        public int Push(int input)
        {
            var result = Conversion.Oct(input);
            return result.Length > 4 ? input : int.Parse(result);
        }
    }
    
    private sealed class BackspaceButton : IButton
    {
        public int Push(int input)
        {
            var inputString = input.ToString();
            if (inputString.Length == 1)
            {
                return 0;
            }
            
            return int.Parse(inputString[..^1]);
        }
    }

    private static void PushButtons(List<IButton> buttons, int displayedValue, HashSet<int> possibleDisplayedValues)
    {
        foreach (var button in buttons)
        {
            var newValue = button.Push(displayedValue);
            if (!possibleDisplayedValues.Add(newValue))
            {
                continue;
            }

            PushButtons(buttons, newValue, possibleDisplayedValues);
        }
    }
    
    private static List<IButton> ParseButtons(string line)
    {
        var commandStrings = line.Split();
        var commands = new List<IButton>(commandStrings.Length);

        foreach (var commandString in commandStrings)
        {
            commands.Add(ParseButton(commandString));
        }
        
        return commands;
    }

    private static IButton ParseButton(string buttonString)
    {
        if (buttonString.Contains('*'))
        {
            return new MultiplyButton(buttonString[2] - '0');
        }
        
        if (buttonString.Contains('/'))
        {
            return new DivideButton(buttonString[2] - '0');
        }
        
        if (buttonString.Contains("->"))
        {
            return new ReplaceButton(buttonString[1], buttonString[4]);
        }

        if (buttonString.Contains("oct"))
        {
            return new OctalButton();
        }

        if (buttonString.Contains("bksp"))
        {
            return new BackspaceButton();
        }
        
        return new AppendButton(buttonString[1] - '0');
    }
}