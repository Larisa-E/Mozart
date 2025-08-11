using System;

namespace Mozart
{
    internal static class RandomUtility
    {
        private static readonly Random _rand = new();

        public static int RollDice(int min, int max)
        {
            return _rand.Next(min, max + 1);
        }
    }
}