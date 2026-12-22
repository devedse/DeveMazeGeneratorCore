using DeveMazeGeneratorCore.Generators.Helpers;

namespace DeveMazeGeneratorCore.Factories
{
    public interface IRandomFactory<TRandom> where TRandom : struct, IRandom
    {
        TRandom Create(int seed);
    }
}