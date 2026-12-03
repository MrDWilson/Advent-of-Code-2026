using AdventOfCode.Models;
using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions;

public class Day01(IFileLoader fileLoader, IOptions<SolutionOptions> options) : SolutionBase(fileLoader, options)
{
    public override int Day => 1;

    public override async Task<string> Solve()
    {
        var values = await LoadLines<int>();

        if (CurrentOptions.SolutionType is SolutionType.First)
            return values.Distinct().OrderByDescending(x => values.Count(y => x == y)).Take(3).Aggregate((x, y) => x * y).ToString();
        else
            return values.Distinct().OrderBy(x => values.Count(y => x == y)).Take(3).Aggregate((x, y) => x * y).ToString();
    }
}