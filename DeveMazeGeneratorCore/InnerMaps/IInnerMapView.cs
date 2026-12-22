namespace DeveMazeGeneratorCore.InnerMaps
{
    /// <summary>
    /// A small struct that reads and writes the cells of an InnerMap.
    /// Implement this on a (non generic) struct: the JIT then compiles a separate version of the algorithm for it, with the cell access inlined.
    /// </summary>
    public interface IInnerMapView
    {
        int Width { get; }
        int Height { get; }

        bool this[int x, int y] { get; set; }
    }

    /// <summary>
    /// Work that runs on a map. See <see cref="InnerMap.Accept{TOperation}(ref TOperation)"/>.
    /// </summary>
    public interface IInnerMapOperation
    {
        void Execute<TMap>(TMap map) where TMap : struct, IInnerMapView;
    }
}
