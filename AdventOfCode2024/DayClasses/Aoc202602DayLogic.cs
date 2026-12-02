using AdventOfCodeApp.DayClasses;
using AdventOfCodeApp.Util.FileReaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2024.DayClasses
{
    internal class Aoc202602DayLogic : IDayLogic

    {
        public Dictionary<int, Dictionary<int, long>> ExpectedTestResults => new()
        {
            { 1, new() { { 1, 16 }, { 2, 11}, { 3, 30}, { 4, 35} } },
            { 2, new() { { 1, 32 }, { 2, 33}, { 3, 55}, { 4, 103} } }

        };

        private string _pattern = "roygbv";

        public long RunQuestion1(FileInfo file, bool isBenchmark = false)
        {
            var reader = new CleanFileReader();
            var instructions = reader.GetReadableFileContent(file, isBenchmark);

            var distanceDict = BuildDistanceDict();

            var currPos = 'r';
            var result = 0;

            foreach (var entry in instructions)
            {
                result += distanceDict[(currPos, entry)];
                currPos = entry;
            }

            return result;
        }

        public long RunQuestion2(FileInfo file, bool isBenchmark = false)
        {
            var reader = new CleanFileReader();
            var instructions = reader.GetReadableFileContent(file, isBenchmark);

            var distanceDict = BuildDistanceDict();

            Dictionary<char, int> instructionDict = new() { { 'r', 0 }, { 'o', 0 }, { 'y', 0 }, { 'g', 0 }, { 'b', 0 }, { 'v', 0 } };
            foreach (var entry in instructions)
            {
                instructionDict[entry]++;
            }

            var currPos = 'r';
            var result = 0;
            var nextPos = 'r';
            while (true)
            {
                if (instructionDict[nextPos] == 0)
                {
                    nextPos = nextPos == 'r' ? 'v' : _pattern[_pattern.IndexOf(nextPos) - 1];
                    if (nextPos == 'r')
                    {
                        break;
                    }
                    continue;
                }

                result += distanceDict[(currPos, nextPos)];
                instructionDict[nextPos]--;
                if (currPos != nextPos)
                {
                    currPos = nextPos;
                }
            }


            return result;
        }

        private Dictionary<(char curr, char next), int> BuildDistanceDict()
        {
            Dictionary<(char curr, char next), int> distanceDict = new();
            var repeatedPattern = _pattern + _pattern;
            for (int i = 0; i < 6; i++)
            {
                var curr = repeatedPattern[i];
                for (int j = i + 1; j < i + 7; j++)
                {
                    var next = repeatedPattern[j];
                    distanceDict[(curr, next)] = j - i;
                }
            }
            return distanceDict;
        }
    }
}
