using System;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.InnerMaps
{
    /// <summary>
    /// Faster version of BitArreintjeFastInnerMap that stores all columns in one array.
    /// It's also stricter, every cell outside of the map throws an exception. This means that AlgorithmDivisionDynamic and
    /// AlgorithmDivisionDynamicWithPath don't work with this map for sizes like 255x256, since they write outside of their tiles there.
    /// </summary>
    public class BitArreintjeFastInnerMap_V2 : InnerMap
    {
        //All columns are stored after each other, every column takes _longsPerColumn longs
        private readonly long[] _innerData;
        private readonly int _longsPerColumn;

        public BitArreintjeFastInnerMap_V2(int width, int height)
            : base(width, height)
        {
            _longsPerColumn = height / 64 + 1;
            _innerData = new long[(long)width * _longsPerColumn];
        }

        public override void FillMap(bool state)
        {
            //-1 is all 1's
            Array.Fill(_innerData, state ? -1L : 0L);
        }

        public override InnerMap Clone()
        {
            var innerMapTarget = new BitArreintjeFastInnerMap_V2(Width, Height);
            Array.Copy(_innerData, innerMapTarget._innerData, _innerData.Length);
            return innerMapTarget;
        }

        public override bool this[int x, int y]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return (_innerData[GetIndex(x, y)] & 1L << y) != 0;
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                if (value)
                {
                    _innerData[GetIndex(x, y)] |= 1L << y;
                }
                else
                {
                    _innerData[GetIndex(x, y)] &= ~(1L << y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int GetIndex(int x, int y)
        {
            //The array itself already checks x, but a y outside of the map would end up in another column
            if ((uint)y >= (uint)Height)
            {
                ThrowOutsideOfMap(x, y);
            }
            return x * _longsPerColumn + (y >> 6);
        }

        private void ThrowOutsideOfMap(int x, int y)
        {
            throw new IndexOutOfRangeException($"Cell ({x}, {y}) is outside of this map of {Width}x{Height}.");
        }
    }
}
