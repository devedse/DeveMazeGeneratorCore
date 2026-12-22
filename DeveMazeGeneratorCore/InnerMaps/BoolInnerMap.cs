using System;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.InnerMaps
{
    public class BoolInnerMap : InnerMap
    {
        private bool[][] _innerData;

        public BoolInnerMap(int width, int height)
            : base(width, height)
        {
            _innerData = new bool[width][];
            for (int i = 0; i < width; i++)
            {
                _innerData[i] = new bool[height];
            }
        }

        public override void FillMap(bool state)
        {
            for (int i = 0; i < _innerData.Length; i++)
            {
                var arrayHere = _innerData[i];
                for (int y = 0; y < arrayHere.Length; y++)
                {
                    arrayHere[y] = state;
                }
            }
        }

        public override InnerMap Clone()
        {
            throw new NotImplementedException("Clone is not yet implemented for BoolInnerMap");
            //var innerMapTarget = new BitArreintjeFastInnerMap(Width, Height);
            //for (int i = 0; i < innerData.Length; i++)
            //{
            //    innerMapTarget.innerData[i] = innerData[i].Clone();
            //}
            //return innerMapTarget;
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
            if (GetType() == typeof(BoolInnerMap))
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
            private readonly bool[][] _innerData;

            public int Width { get; }
            public int Height { get; }

            public View(bool[][] innerData, int width, int height)
            {
                _innerData = innerData;
                Width = width;
                Height = height;
            }

            public bool this[int x, int y]
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => _innerData[x][y];
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                set => _innerData[x][y] = value;
            }
        }
    }
}
