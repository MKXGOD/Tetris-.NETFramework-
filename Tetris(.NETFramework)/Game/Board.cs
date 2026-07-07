using System;
using Tetris.Models;

namespace Tetris.Game
{
    public class Board
    {
        public const int Width = 10;
        public const int Height = 20;

        // grid[y,x]
        private int[,] grid;

        public Board()
        {
            grid = new int[Height, Width];
            Clear();
        }

        public void Clear()
        {
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    grid[y, x] = 0;
        }

        // Проверка столкновения фигуры при заданной позиции и возможной альтернативной матрице
        public bool IsCollision(Figure fig, int newX, int newY, int[,] shapeOverride = null)
        {
            int[,] shape = shapeOverride ?? fig.Shape;
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (shape[r, c] == 0) continue;

                    int boardX = newX + c;
                    int boardY = newY + r;

                    // Проверка границ
                    if (boardX < 0 || boardX >= Width || boardY < 0 || boardY >= Height)
                        return true;

                    if (grid[boardY, boardX] == 1)
                        return true;
                }
            }

            return false;
        }

        public void AddFigure(Figure fig)
        {
            int[,] shape = fig.Shape;
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (shape[r, c] == 0) continue;
                    int boardX = fig.X + c;
                    int boardY = fig.Y + r;
                    if (boardY >= 0 && boardY < Height && boardX >= 0 && boardX < Width)
                        grid[boardY, boardX] = 1;
                }
            }
        }

        public int ClearFullLines()
        {
            int cleared = 0;

            for (int y = Height - 1; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < Width; x++)
                {
                    if (grid[y, x] == 0)
                    {
                        full = false;
                        break;
                    }
                }

                if (full)
                {
                    cleared++;
                    // Сдвигаем всё сверху вниз
                    for (int ty = y; ty > 0; ty--)
                    {
                        for (int tx = 0; tx < Width; tx++)
                        {
                            grid[ty, tx] = grid[ty - 1, tx];
                        }
                    }

                    // Верхняя строка очищается
                    for (int tx = 0; tx < Width; tx++)
                        grid[0, tx] = 0;

                    // После сдвига, проверим эту же строку снова
                    y++;
                }
            }

            return cleared;
        }

        public void Draw(Figure current)
        {
            Console.SetCursorPosition(0, 0);

            int cellWidth = 2; // число символов на одну клетку по горизонтали

            // Верхняя граница
            Console.WriteLine("+" + new string('-', Width * cellWidth) + "+");

            for (int y = 0; y < Height; y++)
            {
                Console.Write("|");
                for (int x = 0; x < Width; x++)
                {
                    bool filled = grid[y, x] == 1;

                    // Проверяем текущую фигуру
                    if (!filled && current != null)
                    {
                        int relX = x - current.X;
                        int relY = y - current.Y;
                        if (relX >= 0 && relY >= 0 && relY < current.Shape.GetLength(0) && relX < current.Shape.GetLength(1))
                        {
                            if (current.Shape[relY, relX] == 1)
                                filled = true;
                        }
                    }

                    // Печатаем cellWidth символов для каждой клетки
                    string cell = filled ? new string('█', cellWidth) : new string(' ', cellWidth);
                    Console.Write(cell);
                }
                Console.WriteLine("|");
            }

            // Нижняя граница
            Console.WriteLine("+" + new string('-', Width * cellWidth) + "+");
        }
    }
}
