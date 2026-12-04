using System.Drawing;
using AdventOfCode.Models;
using AdventOfCode.Services;
using Microsoft.Extensions.Options;

namespace AdventOfCode.Solutions;

public class Day03(IFileLoader fileLoader, IOptions<SolutionOptions> options) : SolutionBase(fileLoader, options)
{
    public override int Day => 3;

    public override async Task<string> Solve()
    {
        var grid = await LoadGrid<char>();
        var trees = grid.FindItems('#').ToHashSet();

        long count = 0;

        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                if (a == b)
                    continue;

                var dx = b.X - a.X;
                var dy = b.Y - a.Y;

                var c = (a.X - dy, a.Y + dx);
                var d = (b.X - dy, b.Y + dx);

                if (trees.Contains(new Point(c.Item1, c.Item2)) && trees.Contains(new Point(d.Item1, d.Item2)))
                    count++;
            }
        }

        return (count / 4).ToString();
    }
}