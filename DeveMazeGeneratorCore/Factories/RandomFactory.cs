using DeveMazeGeneratorCore.Generators.Helpers;

namespace DeveMazeGeneratorCore.Factories
{
    public class RandomFactory<T> : IRandomFactory<T> where T : struct, IRandom
    {
        public T Create(int seed)
        {
            var typeSwitcher = new TypeSwitch<IRandom>()
                .Case(() => new NetRandom(seed))
                .Case(() => new XorShiftRandom(seed));

            var createdObject = typeSwitcher.Switch(typeof(T));
            return (T)createdObject;
        }
    }
}
