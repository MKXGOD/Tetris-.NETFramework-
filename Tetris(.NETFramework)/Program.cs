using System;
using Tetris.Game;

namespace Tetris
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            var manager = new GameManager();
            manager.Start();
        }
    }
}
