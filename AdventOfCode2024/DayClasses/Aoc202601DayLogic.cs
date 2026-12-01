using AdventOfCodeApp.DayClasses;
using AdventOfCodeApp.Util.FileReaders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2024.DayClasses
{
    internal class Aoc202601DayLogic : IDayLogic
    {
        public Dictionary<int, Dictionary<int, long>> ExpectedTestResults => new()
        {
            {1, new() {{1,186276 }  } },
            {2, new() {{1, 193050 }  } },
        };

        public long RunQuestion1(FileInfo file, bool isBenchmark = false)
        {
            var reader = new LineSplitFileReader();
            var content = reader.GetReadableFileContent(file, isBenchmark);

            var dict = new Dictionary<string, int>();
            foreach (var line in content)
            {
                if (!dict.ContainsKey(line))
                {
                    dict[line] = 0;
                }
                dict[line]++;
            }
            (int id, int val) top1 = (0, 0);
            (int id, int val) top2 = (0, 0);
            (int id, int val) top3 = (0,0);
            int val = 0;
            foreach (var key in dict.Keys)
            {
                val = dict[key];
                if (val >= top1.val)
                {
                    top3 = top2;
                    top2 = top1;
                    top1 = (int.Parse(key), val);
                }
                else if (val >= top2.val)
                {
                    top3 = top2;
                    top2 = (int.Parse(key), val);
                }
                else if (val > top3.val)
                {
                    top3 = (int.Parse(key), val);
                }
            }

            return top3.id * top2.id * top1.id;
        }

        public long RunQuestion2(FileInfo file, bool isBenchmark = false)
        {
            var reader = new LineSplitFileReader();
            var content = reader.GetReadableFileContent(file, isBenchmark);

            var dict = new Dictionary<string, int>();
            foreach (var line in content)
            {
                if (!dict.ContainsKey(line))
                {
                    dict[line] = 0;
                }
                dict[line]++;
            }
            (int id, int val) top1 = (0, int.MaxValue);
            (int id, int val) top2 = (0, int.MaxValue);
            (int id, int val) top3 = (0, int.MaxValue);
            int val = 0;
            foreach (var key in dict.Keys)
            {
                val = dict[key];
                if (val <= top1.val)
                {
                    top3 = top2;
                    top2 = top1;
                    top1 = (int.Parse(key), val);
                }
                else if (val <= top2.val)
                {
                    top3 = top2;
                    top2 = (int.Parse(key), val);
                }
                else if (val < top3.val)
                {
                    top3 = (int.Parse(key), val);
                }
            }

            return top3.id * top2.id * top1.id;
        }
    }
}
