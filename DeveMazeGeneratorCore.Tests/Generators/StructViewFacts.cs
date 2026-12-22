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
            var expected = Generate(new PlainInnerMap(width, height), new XorShiftRandom(seed));

            Assert.Equal(expected, Generate(new BitArreintjeFastInnerMap(width, height), new XorShiftRandom(seed)));
            Assert.Equal(expected, Generate(new BitArreintjeFastInnerMap_V2(width, height), new XorShiftRandom(seed)));
            Assert.Equal(expected, Generate(new BitArreintjeFastChunkedInnerMap(width, height), new XorShiftRandom(seed)));
            Assert.Equal(expected, Generate(new BoolInnerMap(width, height), new XorShiftRandom(seed)));
        }

        [Fact]
        public void RandomsWithAndWithoutViewGiveTheSameMaze()
        {
            Assert.Equal(Generate(new BoolInnerMap(129, 77), new PlainRandom(new XorShiftRandom(3))), Generate(new BoolInnerMap(129, 77), new XorShiftRandom(3)));
            Assert.Equal(Generate(new BoolInnerMap(129, 77), new PlainRandom(new NetRandom(3))), Generate(new BoolInnerMap(129, 77), new NetRandom(3)));
        }

        [Fact]
        public void RandomContinuesWhereTheMazeStopped()
        {
            var plain = new XorShiftRandom(3);
            var withView = new XorShiftRandom(3);

            Generate(new BoolInnerMap(65, 65), new PlainRandom(plain));
            Generate(new BoolInnerMap(65, 65), withView);

            Assert.Equal(plain.Next(), withView.Next());
        }

        private static string Generate<M>(M map, IRandom random) where M : InnerMap
        {
            new AlgorithmBacktrack2Deluxe2_AsByte().GoGenerate(map.Width, map.Height, 0, new FixedMapFactory<M>(map), new FixedRandomFactory(random), new NoAction());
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

        private class PlainRandom : IRandom
        {
            private readonly IRandom _random;

            public PlainRandom(IRandom random)
            {
                _random = random;
            }

            public int Next() => _random.Next();
            public int Next(int maxValue) => _random.Next(maxValue);
            public int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);
            public double NextDouble() => _random.NextDouble();
            public void NextBytes(byte[] buffer) => _random.NextBytes(buffer);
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

        private class FixedRandomFactory : IRandomFactory
        {
            private readonly IRandom _random;

            public FixedRandomFactory(IRandom random)
            {
                _random = random;
            }

            public IRandom Create(int seed) => _random;
        }
    }
}
