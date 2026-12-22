using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.Generators.SpeedOptimization;
using DeveMazeGeneratorCore.InnerMaps;

namespace DeveMazeGeneratorCore.Generators
{
    public interface IAlgorithm<out MazeType>
    {
        MazeType GoGenerate<M, TRandom, TAction>(int width, int height, int seed, IInnerMapFactory<M> mapFactory, IRandomFactory<TRandom> randomFactory, TAction pixelChangedCallback) where M : InnerMap where TRandom : struct, IRandom where TAction : struct, IProgressAction;
    }
}
