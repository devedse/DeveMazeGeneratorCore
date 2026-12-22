using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.Generators.SpeedOptimization;
using DeveMazeGeneratorCore.InnerMaps;
using DeveMazeGeneratorCore.Mazes;
using DeveMazeGeneratorCore.Structures;
using System;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.Generators
{
    public class AlgorithmBacktrack2Deluxe2_AsByte : IAlgorithm<Maze>
    {
        public Maze GoGenerate<M, TAction>(int width, int height, int seed, IInnerMapFactory<M> mapFactory, IRandomFactory randomFactory, TAction pixelChangedCallback)
            where M : InnerMap
            where TAction : struct, IProgressAction
        {
            var innerMap = mapFactory.Create(width, height);
            var random = randomFactory.Create(seed);

            //M is a class, so generic code that uses it is shared between all map types and has to do a virtual call for every cell.
            //Structs do get their own version. So the map and the random both pass a struct to the code below, which is then compiled for exactly that combination.
            var operation = new MapOperation<TAction>(random, pixelChangedCallback);
            innerMap.Accept(ref operation);

            return new Maze(innerMap);
        }

        private readonly struct MapOperation<TAction> : IInnerMapOperation where TAction : struct, IProgressAction
        {
            private readonly IRandom _random;
            private readonly TAction _pixelChangedCallback;

            public MapOperation(IRandom random, TAction pixelChangedCallback)
            {
                _random = random;
                _pixelChangedCallback = pixelChangedCallback;
            }

            public void Execute<TMap>(TMap map) where TMap : struct, IInnerMapView
            {
                var operation = new RandomOperation<TMap, TAction>(map, _pixelChangedCallback);
                _random.Accept(ref operation);
            }
        }

        private readonly struct RandomOperation<TMap, TAction> : IRandomOperation where TMap : struct, IInnerMapView where TAction : struct, IProgressAction
        {
            private readonly TMap _map;
            private readonly TAction _pixelChangedCallback;

            public RandomOperation(TMap map, TAction pixelChangedCallback)
            {
                _map = map;
                _pixelChangedCallback = pixelChangedCallback;
            }

            public void Execute<TRandom>(TRandom random) where TRandom : struct, IRandomView
            {
                GoGenerateInternal(_map, random, _pixelChangedCallback);
            }
        }

        private static void GoGenerateInternal<TMap, TRandom, TAction>(TMap map, TRandom random, TAction pixelChangedCallback)
            where TMap : struct, IInnerMapView
            where TRandom : struct, IRandomView
            where TAction : struct, IProgressAction
        {
            long totSteps = (map.Width - 1L) / 2L * ((map.Height - 1L) / 2L);
            long currentStep = 1;

            int width = map.Width - 1;
            int height = map.Height - 1;

            //Only contains cells that had another direction left when we moved on, since going back to any other cell is pointless
            var stackje = new MazePoint[256];
            int stackCount = 0;

            int x = 1;
            int y = 1;
            map[1, 1] = true;

            pixelChangedCallback.Invoke(1, 1, currentStep, totSteps);

            while (true)
            {
                bool validLeft = x - 2 > 0 && !map[x - 2, y];
                bool validRight = x + 2 < width && !map[x + 2, y];
                bool validUp = y - 2 > 0 && !map[x, y - 2];
                bool validDown = y + 2 < height && !map[x, y + 2];

                int validLeftByte = Unsafe.As<bool, byte>(ref validLeft);
                int validRightByte = Unsafe.As<bool, byte>(ref validRight);
                int validUpByte = Unsafe.As<bool, byte>(ref validUp);
                int validDownByte = Unsafe.As<bool, byte>(ref validDown);

                int targetCount = validLeftByte + validRightByte + validUpByte + validDownByte;

                if (targetCount == 0)
                {
                    if (stackCount == 0)
                    {
                        break;
                    }

                    stackCount--;
                    MazePoint previous = stackje[stackCount];
                    x = previous.X;
                    y = previous.Y;
                }
                else
                {
                    currentStep++;

                    //Always write the cell, but only keep it when there's another direction left. This saves an unpredictable branch
                    if (stackCount == stackje.Length)
                    {
                        Array.Resize(ref stackje, stackje.Length * 2);
                    }
                    stackje[stackCount] = new MazePoint(x, y);
                    stackCount += targetCount > 1 ? 1 : 0;

                    var chosenDirection = random.Next(targetCount);
                    int countertje = 0;

                    bool actuallyGoingLeft = validLeft & chosenDirection == countertje;
                    countertje += validLeftByte;

                    bool actuallyGoingRight = validRight & chosenDirection == countertje;
                    countertje += validRightByte;

                    bool actuallyGoingUp = validUp & chosenDirection == countertje;
                    countertje += validUpByte;

                    bool actuallyGoingDown = validDown & chosenDirection == countertje;

                    int stepX = Unsafe.As<bool, byte>(ref actuallyGoingRight) - Unsafe.As<bool, byte>(ref actuallyGoingLeft);
                    int stepY = Unsafe.As<bool, byte>(ref actuallyGoingDown) - Unsafe.As<bool, byte>(ref actuallyGoingUp);

                    var xInBetween = x + stepX;
                    var yInBetween = y + stepY;

                    x = xInBetween + stepX;
                    y = yInBetween + stepY;

                    map[xInBetween, yInBetween] = true;
                    map[x, y] = true;

                    pixelChangedCallback.Invoke(xInBetween, yInBetween, currentStep, totSteps);
                    pixelChangedCallback.Invoke(x, y, currentStep, totSteps);
                }
            }

            random.Finish();
        }
    }
}
