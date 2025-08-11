namespace Mozart
{
    internal static class TrioComposer
    {
        public static void PlayTrio(string instrument)
        {
            Console.WriteLine("Playing Trio...");
            for (int i = 0; i < 16; i++)
            {
                int dice = RandomUtility.RollDice(1, 6);
                string filename = System.IO.Path.Combine(instrument, $"trio{i}-{dice}.wav");
                WavPlayer.PlayWav(filename, $"Trio phrase {i + 1} (dice: {dice})");
            }
        }
    }
}