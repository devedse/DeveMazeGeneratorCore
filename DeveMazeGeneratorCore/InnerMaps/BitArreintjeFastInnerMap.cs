using DeveMazeGeneratorCore.InnerMaps.InnerStuff;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.InnerMaps
{
    public class BitArreintjeFastInnerMap : InnerMap
    {
        private BitArreintjeFastInnerMapArray[] _innerData;

        public BitArreintjeFastInnerMap(int width, int height)
            : base(width, height)
        {
            _innerData = new BitArreintjeFastInnerMapArray[width];
            for (int i = 0; i < width; i++)
            {
                _innerData[i] = new BitArreintjeFastInnerMapArray(height);
            }
        }

        public override void FillMap(bool state)
        {
            for (int i = 0; i < _innerData.Length; i++)
            {
                _innerData[i].FillMap(state);
            }
        }

        public override InnerMap Clone()
        {
            var innerMapTarget = new BitArreintjeFastInnerMap(Width, Height);
            for (int i = 0; i < _innerData.Length; i++)
            {
                innerMapTarget._innerData[i] = _innerData[i].Clone();
            }
            return innerMapTarget;
        }

        public override bool this[int x, int y]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return _innerData[x][y];
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                _innerData[x][y] = value;
            }
        }

        public override void Accept<TOperation>(ref TOperation operation)
        {
            if (GetType() == typeof(BitArreintjeFastInnerMap))
            {
                operation.Execute(new View(_innerData, Width, Height));
            }
            else
            {
                //A subclass can have its own indexer, which has to be respected
                base.Accept(ref operation);
            }
        }

        private readonly struct View : IInnerMapView
        {
            private readonly BitArreintjeFastInnerMapArray[] _innerData;

            public int Width { get; }
            public int Height { get; }

            public View(BitArreintjeFastInnerMapArray[] innerData, int width, int height)
            {
                _innerData = innerData;
                Width = width;
                Height = height;
            }

            public bool this[int x, int y]
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get
                {
                    return _innerData[x][y];
                }
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                set
                {
                    _innerData[x][y] = value;
                }
            }
        }
    }
}
