using AdventOfCode.Helpers;
using AdventOfCode.Models;
using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions;

public class Day02(IFileLoader fileLoader, IOptions<SolutionOptions> options) : SolutionBase(fileLoader, options)
{
    public override int Day => 2;

    const string route = "roygbv";

    public override async Task<string> Solve()
    {
        var rawSteps = await LoadRaw<string>();
        var steps = new Queue<char>([.. rawSteps]);

        if (CurrentOptions.SolutionType == SolutionType.First)
        {
            return GetDistance(steps).ToString();
        }
        else
        {
            int GetDistanceToStep(char start, char end)
            {
                if (start == end) return 6;
                if (route.StartsWith(end)) return 6 - route.IndexOf(start);
                return Math.Abs(route.IndexOf(start) - route.IndexOf(end));
            }

            var remainingSteps = steps.ToList();
            var orderedSteps = new List<char>();
            char currentLocation = 'r';
            foreach(var item in Enumerable.Range(0, steps.Count))
            {
                var stepOptions = remainingSteps.Distinct();
                var best = stepOptions.MaxBy(x => GetDistanceToStep(currentLocation, x));
                orderedSteps.Add(best);
                remainingSteps.Remove(best);
            }

            return GetDistance(new Queue<char>(orderedSteps)).ToString();
        }
    }

    static int GetDistance(Queue<char> steps)
    {
        var distance = 0;
        foreach ((char item, int index) in RepeatItems(route).Select((x, y) => (x, y)))
        {
            if (index == 0) continue;

            if (item == steps.Peek())
                steps.Dequeue();

            if (steps.Count == 0)
            {
                distance = index;
                break;
            }
        }

        return distance;
    }

    static IEnumerable<char> RepeatItems(string items)
    {
        var chars = items.ToArray();
        var charCount = chars.Length;
        var index = 0;
        while (true)
        {
            yield return chars[index];
            if (index == charCount - 1)
                index = 0;
            else
                index++;
        }
    }
}