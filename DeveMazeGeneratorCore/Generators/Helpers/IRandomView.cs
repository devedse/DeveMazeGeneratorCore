namespace DeveMazeGeneratorCore.Generators.Helpers
{
    /// <summary>
    /// A small struct that generates the same numbers as an IRandom.
    /// Implement this on a (non generic) struct: the JIT then compiles a separate version of the algorithm for it, with the call inlined.
    /// </summary>
    public interface IRandomView
    {
        /// <summary>
        /// Returns an integer between 0 and maxValue
        /// </summary>
        /// <param name="maxValue">MaxValue exclusive</param>
        int Next(int maxValue);

        /// <summary>
        /// Has to be called when done, puts the state back in the IRandom that this view came from.
        /// </summary>
        void Finish();
    }

    /// <summary>
    /// Work that uses random numbers. See <see cref="IRandom.Accept{TOperation}(ref TOperation)"/>.
    /// </summary>
    public interface IRandomOperation
    {
        void Execute<TRandom>(TRandom random) where TRandom : struct, IRandomView;
    }

    internal readonly struct InterfaceRandomView : IRandomView
    {
        private readonly IRandom _random;

        public InterfaceRandomView(IRandom random)
        {
            _random = random;
        }

        public int Next(int maxValue) => _random.Next(maxValue);

        public void Finish()
        {
        }
    }
}
