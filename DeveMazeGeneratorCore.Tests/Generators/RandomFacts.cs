using DeveMazeGeneratorCore.ExtensionMethods;
using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators.Helpers;
using System;
using System.Linq;
using Xunit;

namespace DeveMazeGeneratorCore.Tests.Generators
{
    public class RandomFacts
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1337)]
        [InlineData(-5)]
        [InlineData(int.MaxValue)]
        public void NetRandomGivesTheSameNumbersAsSystemRandom(int seed)
        {
            var expected = new Random(seed);
            var actual = new RandomFactory<NetRandom>().Create(seed);

            for (int i = 1; i < 1000; i++)
            {
                Assert.Equal(expected.Next(), actual.Next());
                Assert.Equal(expected.Next(i), actual.Next(i));
                Assert.Equal(expected.Next(-i, i), actual.Next(-i, i));
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(1000)]
        [InlineData(1 << 21)]
        [InlineData((1 << 21) + 1)]
        [InlineData(int.MaxValue)]
        public void XorShiftRandomScalesTheSameWayAsWithDoubles(int upperBound)
        {
            var random = new RandomFactory<XorShiftRandom>().Create(1337);
            var sameRandom = new RandomFactory<XorShiftRandom>().Create(1337);

            for (int i = 0; i < 10000; i++)
            {
                var expected = (int)(1.0 / (uint.MaxValue + 1.0) * sameRandom.NextUInt() * upperBound);
                Assert.Equal(expected, random.Next(upperBound));
            }
        }

        [Fact]
        public void XorShiftRandomKeepsGivingTheSameNumbersForASeed()
        {
            var random = new XorShiftRandom(1337);

            var numbers = Enumerable.Range(0, 5).Select(_ => random.Next(1000)).ToArray();

            Assert.Equal(new[] { 960, 480, 321, 91, 446 }, numbers);
        }

        [Fact]
        public void XorShiftRandomsWithoutSeedAreDifferent()
        {
            var first = new XorShiftRandom();
            var second = new XorShiftRandom();

            Assert.NotEqual(first.NextUInt(), second.NextUInt());
        }

        [Fact]
        public void RandomPassedWithRefContinuesWhereTheMethodStopped()
        {
            var random = new XorShiftRandom(3);
            var untouched = new XorShiftRandom(3);

            Enumerable.Range(0, 10).ToList().RandomPermutation(ref random);

            for (int i = 0; i < 9; i++)
            {
                untouched.NextUInt();
            }
            Assert.Equal(untouched.NextUInt(), random.NextUInt());
        }
    }
}
