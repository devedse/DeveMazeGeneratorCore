using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.Generators.SpeedOptimization;
using DeveMazeGeneratorCore.InnerMaps;
using Xunit;

namespace DeveMazeGeneratorCore.Tests.Generators
{
    public class StructViewFacts
    {
        [Theory]
        [InlineData(128, 128, 1337)]
        [InlineData(64, 200, -5)]
        [InlineData(512, 8, 42)]
        public void EveryMapTypeGivesTheSameMaze(int width, int height, int seed)
        {
            //PlainInnerMap has no view, so this goes through the normal indexer
            var expected = Generate(new PlainInnerMap(width, height), seed);

            Assert.Equal(expected, Generate(new BitArreintjeFastInnerMap(width, height), seed));
            Assert.Equal(expected, Generate(new BitArreintjeFastInnerMap_V2(width, height), seed));
            Assert.Equal(expected, Generate(new BitArreintjeFastChunkedInnerMap(width, height), seed));
            Assert.Equal(expected, Generate(new BoolInnerMap(width, height), seed));
        }

        private static string Generate<M>(M map, int seed) where M : InnerMap
        {
            new AlgorithmBacktrack2Deluxe2_AsByte().GoGenerate(map.Width, map.Height, seed, new FixedMapFactory<M>(map), new RandomFactory<XorShiftRandom>(), new NoAction());
            return map.GenerateMapAsString();
        }

        private class PlainInnerMap : InnerMap
        {
            private readonly bool[,] _data;

            public PlainInnerMap(int width, int height) : base(width, height)
            {
                _data = new bool[width, height];
            }

            public override bool this[int x, int y]
            {
                get => _data[x, y];
                set => _data[x, y] = value;
            }
        }

        private class FixedMapFactory<M> : IInnerMapFactory<M> where M : InnerMap
        {
            private readonly M _map;

            public FixedMapFactory(M map)
            {
                _map = map;
            }

            public M Create(int width, int height) => _map;
            public M Create(int width, int height, int startX, int startY) => _map;
        }
    }
}
