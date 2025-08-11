namespace Mozart
{
    internal static class MinuetComposer
    {
        public static void PlayMinuet(string instrument)
        {
            Console.WriteLine("Playing Minuet...");
            for (int i = 0; i < 16; i++)
            {
                int dice1 = RandomUtility.RollDice(1, 6);
                int dice2 = RandomUtility.RollDice(1, 6);
                int sum = dice1 + dice2; // 2-12
                string filename = System.IO.Path.Combine(instrument, $"minuet{i}-{sum}.wav");
                WavPlayer.PlayWav(filename, $"Minuet phrase {i + 1} (dice: {dice1}+{dice2}={sum})");
            }
        }
    }
}