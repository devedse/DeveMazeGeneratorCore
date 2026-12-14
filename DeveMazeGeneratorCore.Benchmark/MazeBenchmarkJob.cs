using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;
using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.Generators.SpeedOptimization;
using DeveMazeGeneratorCore.InnerMaps;
using DeveMazeGeneratorCore.Mazes;
using System.Collections.Generic;

namespace DeveMazeGeneratorCore.Benchmark
{
    [MemoryDiagnoser]
    //[InliningDiagnoser]
    //[TailCallDiagnoser]
    //[EtwProfiler]
    //[ConcurrencyVisualizerProfiler]
    //[NativeMemoryProfiler]
    //[ThreadingDiagnoser]
    [JsonExporterAttribute.Full]
    [JsonExporterAttribute.FullCompressed]
    [
        //DeveJob(RuntimeMoniker.Net60, launchCount: 1, warmupCount: 4, targetCount: 50, invocationCount: 1),
        //DeveJob(RuntimeMoniker.Net70, launchCount: 1, warmupCount: 4, targetCount: 10, invocationCount: 1),
        DeveJob(RuntimeMoniker.Net80, launchCount: 1, warmupCount: 4, targetCount: 10, invocationCount: 1),
        DeveJob(RuntimeMoniker.Net90, launchCount: 1, warmupCount: 4, targetCount: 10, invocationCount: 1),
        DeveJob(RuntimeMoniker.Net10_0, launchCount: 1, warmupCount: 4, targetCount: 10, invocationCount: 1),
    ]
    [AsciiDocExporter]
    [HtmlExporter]
    [MarkdownExporterAttribute.GitHub]
    [MinColumn, MaxColumn]
    [Config(typeof(Config))]
    public class MazeBenchmarkJob
    {
        private const int SIZE = 4096 * 2 * 2;
        private const int SEED = 1337;

        private InnerMapFactory<BitArreintjeFastInnerMap> _innerMapFactory = new InnerMapFactory<BitArreintjeFastInnerMap>();
        private InnerMapAccessorFactory<BitArreintjeFastInnerMap> _innerMapAccessorFactory;
        private RandomFactory<XorShiftRandom> _randomFactory = new RandomFactory<XorShiftRandom>();
        private NoAction _action = new NoAction();

        public MazeBenchmarkJob()
        {
            _innerMapAccessorFactory = new InnerMapAccessorFactory<BitArreintjeFastInnerMap>(_innerMapFactory);
        }

        public IEnumerable<object> Algorithms()
        {
            //yield return new AlgorithmBacktrack();
            //yield return new AlgorithmBacktrack2();
            //yield return new AlgorithmBacktrack2Deluxe_AsByte();
            yield return new AlgorithmBacktrack2Deluxe2_AsByte();
            yield return new AlgorithmBacktrack2Deluxe2_AsByte_LookupTable();
            //yield return new AlgorithmBacktrack2Deluxe2WithBorder_AsByte();
            //yield return new AlgorithmBacktrack3();
            //yield return new AlgorithmBacktrack4();
            //yield return new AlgorithmKruskal();
        }

        [Benchmark(Baseline = true)]
        [ArgumentsSource(nameof(Algorithms))]
        public void Simple(IAlgorithm<Maze> algorithm)
        {
            algorithm.GoGenerate(SIZE, SIZE, SEED, _innerMapFactory, _randomFactory, _action);
        }

        [Benchmark]
        public void OptimizedStructAccessor()
        {
            var algorithm = new AlgorithmBacktrack2Deluxe2_AsByte();
            algorithm.GoGenerateOptimized(SIZE, SIZE, SEED, _innerMapAccessorFactory, _randomFactory, _action);
        }

        private class Config : ManualConfig
        {
            public Config()
            {
                SummaryStyle = SummaryStyle.Default.WithMaxParameterColumnWidth(200);
            }
        }
    }
}
