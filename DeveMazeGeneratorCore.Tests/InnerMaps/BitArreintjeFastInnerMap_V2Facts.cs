using DeveMazeGeneratorCore.Generators;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.InnerMaps;
using System;
using Xunit;

namespace DeveMazeGeneratorCore.Tests.InnerMaps
{
    public class BitArreintjeFastInnerMap_V2Facts
    {
        [Theory]
        [InlineData(10, 63)]
        [InlineData(10, 64)]
        [InlineData(10, 65)]
        [InlineData(3, 200)]
        public void EveryCellIsStoredSeparately(int width, int height)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var map = new BitArreintjeFastInnerMap_V2(width, height);
                    map[x, y] = true;

                    var clone = map.Clone();
                    map[x, y] = false;

                    for (int xx = 0; xx < width; xx++)
                    {
                        for (int yy = 0; yy < height; yy++)
                        {
                            Assert.False(map[xx, yy]);
                            Assert.Equal(xx == x && yy == y, clone[xx, yy]);
                        }
                    }
                }
            }
        }

        [Theory]
        [InlineData(2, -1)]
        [InlineData(2, 70)]
        [InlineData(2, 128)]
        [InlineData(-1, 0)]
        [InlineData(10, 0)]
        public void CellsOutsideOfTheMapThrow(int x, int y)
        {
            var map = new BitArreintjeFastInnerMap_V2(10, 70);

            Assert.Throws<IndexOutOfRangeException>(() => map[x, y]);
            Assert.Throws<IndexOutOfRangeException>(() => map[x, y] = true);
        }

        [Theory]
        [InlineData(128, 128, 1337)]
        [InlineData(255, 256, 42)]
        [InlineData(77, 300, -5)]
        public void GivesTheSameMazeAsTheFirstVersion(int width, int height, int seed)
        {
            var expected = MazeGenerator.Generate<AlgorithmBacktrack2Deluxe2_AsByte, BitArreintjeFastInnerMap, XorShiftRandom>(width, height, seed, null);
            var actual = MazeGenerator.Generate<AlgorithmBacktrack2Deluxe2_AsByte, BitArreintjeFastInnerMap_V2, XorShiftRandom>(width, height, seed, null);

            Assert.Equal(expected.InnerMap.GenerateMapAsString(), actual.InnerMap.GenerateMapAsString());
        }
    }
}
