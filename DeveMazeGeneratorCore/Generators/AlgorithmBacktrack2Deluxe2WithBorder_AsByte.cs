using DeveMazeGeneratorCore.Factories;
using DeveMazeGeneratorCore.Generators.Helpers;
using DeveMazeGeneratorCore.Generators.SpeedOptimization;
using DeveMazeGeneratorCore.InnerMaps;
using DeveMazeGeneratorCore.Mazes;
using DeveMazeGeneratorCore.Structures;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DeveMazeGeneratorCore.Generators
{
    public class AlgorithmBacktrack2Deluxe2WithBorder_AsByte : IAlgorithm<Maze>
    {
        public Maze GoGenerate<M, TRandom, TAction>(int width, int height, int seed, IInnerMapFactory<M> mapFactory, IRandomFactory<TRandom> randomFactory, TAction pixelChangedCallback)
            where M : InnerMap
            where TRandom : struct, IRandom
            where TAction : struct, IProgressAction
        {
            var innerMap = mapFactory.Create(width + 4, height + 4);
            innerMap.MarkBorderInaccessible();
            var random = randomFactory.Create(seed);

            return GoGenerateInternal(innerMap, ref random, pixelChangedCallback);
        }

        private Maze GoGenerateInternal<M, TRandom, TAction>(M map, ref TRandom random, TAction pixelChangedCallback) where M : InnerMap where TRandom : struct, IRandom where TAction : struct, IProgressAction
        {
            long totSteps = (map.Width - 5L) / 2L * ((map.Height - 5L) / 2L);
            long currentStep = 1;

            var stackje = new Stack<MazePoint>();
            stackje.Push(new MazePoint(3, 3));
            map[3, 3] = true;

            pixelChangedCallback.Invoke(3, 3, currentStep, totSteps);

            while (stackje.Count != 0)
            {
                MazePoint cur = stackje.Peek();

                bool validLeft = !map[cur.X - 2, cur.Y];
                bool validRight = !map[cur.X + 2, cur.Y];
                bool validUp = !map[cur.X, cur.Y - 2];
                bool validDown = !map[cur.X, cur.Y + 2];

                int validLeftByte = Unsafe.As<bool, byte>(ref validLeft);
                int validRightByte = Unsafe.As<bool, byte>(ref validRight);
                int validUpByte = Unsafe.As<bool, byte>(ref validUp);
                int validDownByte = Unsafe.As<bool, byte>(ref validDown);

                int targetCount = validLeftByte + validRightByte + validUpByte + validDownByte;

                if (targetCount == 0)
                {
                    stackje.Pop();
                }
                else
                {
                    currentStep++;
                    var chosenDirection = random.Next(targetCount);
                    int countertje = 0;

                    bool actuallyGoingLeft = validLeft & chosenDirection == countertje;
                    byte actuallyGoingLeftByte = Unsafe.As<bool, byte>(ref actuallyGoingLeft);
                    countertje += validLeftByte;

                    bool actuallyGoingRight = validRight & chosenDirection == countertje;
                    byte actuallyGoingRightByte = Unsafe.As<bool, byte>(ref actuallyGoingRight);
                    countertje += validRightByte;

                    bool actuallyGoingUp = validUp & chosenDirection == countertje;
                    byte actuallyGoingUpByte = Unsafe.As<bool, byte>(ref actuallyGoingUp);
                    countertje += validUpByte;

                    bool actuallyGoingDown = validDown & chosenDirection == countertje;
                    byte actuallyGoingDownByte = Unsafe.As<bool, byte>(ref actuallyGoingDown);

                    var nextX = cur.X + actuallyGoingLeftByte * -2 + actuallyGoingRightByte * 2;
                    var nextY = cur.Y + actuallyGoingUpByte * -2 + actuallyGoingDownByte * 2;

                    var nextXInBetween = cur.X - actuallyGoingLeftByte + actuallyGoingRightByte;
                    var nextYInBetween = cur.Y - actuallyGoingUpByte + actuallyGoingDownByte;

                    stackje.Push(new MazePoint(nextX, nextY));
                    map[nextXInBetween, nextYInBetween] = true;
                    map[nextX, nextY] = true;

                    pixelChangedCallback.Invoke(nextXInBetween, nextYInBetween, currentStep, totSteps);
                    pixelChangedCallback.Invoke(nextX, nextY, currentStep, totSteps);
                }
            }


            return new Maze(map);
        }
    }
}
