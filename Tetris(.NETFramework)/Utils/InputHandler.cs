using System;

namespace Tetris.Utils
{
    public static class InputHandler
    {
        public static bool TryReadKey(out ConsoleKey key)
        {
            if (Console.KeyAvailable)
            {
                var k = Console.ReadKey(true);
                key = k.Key;
                return true;
            }

            key = default(ConsoleKey);
            return false;
        }
    }
}
