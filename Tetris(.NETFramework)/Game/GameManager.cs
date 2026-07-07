using System;
using System.Collections.Generic;
using System.Threading;
using Tetris.Models;
using Tetris.Utils;

namespace Tetris.Game
{
    public class GameManager
    {
        private Board board;
        private Figure current;
        private Random rand;

        private int dropInterval = 500; // миллисекунд

        private List<int[,]> shapes;

        public GameManager()
        {
            board = new Board();
            rand = new Random();
            InitializeShapes();
        }

        private void InitializeShapes()
        {
            shapes = new List<int[,]>()
            {
                // I
                new int[,] { {1,1,1,1} },
                // O
                new int[,] { {1,1}, {1,1} },
                // T
                new int[,] { {1,1,1}, {0,1,0} },
                // L
                new int[,] { {1,0,0}, {1,1,1} },
                // J
                new int[,] { {0,0,1}, {1,1,1} },
                // S
                new int[,] { {0,1,1}, {1,1,0} },
                // Z
                new int[,] { {1,1,0}, {0,1,1} }
            };
        }

        public void Start()
        {
            while (true)
            {
                board.Clear();
                Console.Clear();
                Play();

                Console.CursorVisible = true;
                Console.SetCursorPosition(0, Board.Height + 4);
                Console.WriteLine("Конец игры");
                Console.WriteLine("Нажмите R для перезапуска");
                Console.WriteLine("Нажмите ESC для выхода");

                while (true)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.R)
                    {
                        Console.CursorVisible = false;
                        break; // перезапуск
                    }
                    else if (key == ConsoleKey.Escape)
                    {
                        return; // выход
                    }
                }
            }
        }

        private void Play()
        {
            bool running = true;

            SpawnNewFigure();

            int elapsed = 0;
            const int tick = 20; // миллисекунд

            while (running)
            {
                int interval = dropInterval;

                // Обработка ввода (делегирована в отдельный метод для читаемости)
                ConsoleKey key;
                if (InputHandler.TryReadKey(out key))
                {
                    if (ProcessKey(key))
                    {
                        running = false;
                    }
                }

                // Гравитация
                elapsed += tick;
                if (elapsed >= interval)
                {
                    elapsed = 0;
                    if (!board.IsCollision(current, current.X, current.Y + 1))
                    {
                        current.Y++;
                    }
                    else
                    {
                        // Фигура достигла дна или другой фигуры
                        board.AddFigure(current);
                        board.ClearFullLines();
                        SpawnNewFigure();
                        if (board.IsCollision(current, current.X, current.Y))
                        {
                            running = false;
                        }
                    }
                }

                board.Draw(current);

                Thread.Sleep(tick);
            }
        }

        // Обрабатывает нажатую клавишу и возвращает true при наступлении условия Game Over
        private bool ProcessKey(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    if (!board.IsCollision(current, current.X - 1, current.Y))
                        current.X--;
                    break;
                case ConsoleKey.RightArrow:
                    if (!board.IsCollision(current, current.X + 1, current.Y))
                        current.X++;
                    break;
                case ConsoleKey.DownArrow:
                    if (!board.IsCollision(current, current.X, current.Y + 1))
                    {
                        current.Y++;
                    }
                    else
                    {
                        board.AddFigure(current);
                        board.ClearFullLines();
                        SpawnNewFigure();
                        if (board.IsCollision(current, current.X, current.Y))
                            return true; // конце игры
                    }
                    break;
                case ConsoleKey.UpArrow:
                    // Вращение: проверяем столкновение с использованием повернутой матрицы
                    var rotated = Figure.GetRotated(current.Shape);
                    if (!board.IsCollision(current, current.X, current.Y, rotated))
                    {
                        current.Shape = rotated;
                    }
                    break;
            }

            return false;
        }

        private void SpawnNewFigure()
        {
            int idx = rand.Next(shapes.Count);
            var shape = shapes[idx];
            current = new Figure(shape);
            // Центрируем по горизонтали
            current.X = (Board.Width - current.Width) / 2;
            current.Y = 0;
        }
    }
}
