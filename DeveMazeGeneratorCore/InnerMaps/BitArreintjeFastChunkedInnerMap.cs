using DeveMazeGeneratorCore.InnerMaps.InnerStuff;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.InnerMaps
{
    public class BitArreintjeFastChunkedInnerMap : InnerMap
    {
        private BitArreintjeFastInnerMapArray[] _innerData;

        public const int ChunkSize = 8;
        private int _chunksPerRow;

        public BitArreintjeFastChunkedInnerMap(int width, int height)
            : base(width, height)
        {
            _chunksPerRow = width / ChunkSize;
            var chunkCount = _chunksPerRow * (height / ChunkSize);

            _innerData = new BitArreintjeFastInnerMapArray[chunkCount];
            for (int i = 0; i < chunkCount; i++)
            {
                _innerData[i] = new BitArreintjeFastInnerMapArray(ChunkSize * ChunkSize);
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
            var innerMapTarget = new BitArreintjeFastChunkedInnerMap(Width, Height);
            for (int i = 0; i < _innerData.Length; i++)
            {
                innerMapTarget._innerData[i] = _innerData[i].Clone();
            }
            return innerMapTarget;
        }

        public BitArreintjeFastInnerMapArray GetChunk(int x, int y)
        {
            int chunkX = x / ChunkSize;
            int chunkY = y / ChunkSize;

            var chunkNumber = chunkY * _chunksPerRow + chunkX;

            return _innerData[chunkNumber];
        }

        public override bool this[int x, int y]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                int chunkX = x / ChunkSize;
                int chunkY = y / ChunkSize;

                var chunkNumber = chunkY * _chunksPerRow + chunkX;

                int localX = x % ChunkSize;
                int localY = y % ChunkSize;

                var positionInChunk = localY * ChunkSize + localX;


                return _innerData[chunkNumber][positionInChunk];
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                int chunkX = x / ChunkSize;
                int chunkY = y / ChunkSize;

                var chunkNumber = chunkY * _chunksPerRow + chunkX;

                int localX = x % ChunkSize;
                int localY = y % ChunkSize;

                var positionInChunk = localY * ChunkSize + localX;

                _innerData[chunkNumber][positionInChunk] = value;
            }
        }

        public override void Accept<TOperation>(ref TOperation operation)
        {
            if (GetType() == typeof(BitArreintjeFastChunkedInnerMap))
            {
                operation.Execute(new View(_innerData, _chunksPerRow, Width, Height));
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
            private readonly int _chunksPerRow;

            public int Width { get; }
            public int Height { get; }

            public View(BitArreintjeFastInnerMapArray[] innerData, int chunksPerRow, int width, int height)
            {
                _innerData = innerData;
                _chunksPerRow = chunksPerRow;
                Width = width;
                Height = height;
            }

            public bool this[int x, int y]
            {
                //Same as the indexer above, the shifts and masks are for a ChunkSize of 8
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => _innerData[(y >> 3) * _chunksPerRow + (x >> 3)][(y & 7) << 3 | x & 7];
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                set => _innerData[(y >> 3) * _chunksPerRow + (x >> 3)][(y & 7) << 3 | x & 7] = value;
            }
        }
    }
}
