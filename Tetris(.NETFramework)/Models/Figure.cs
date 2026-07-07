using System;

namespace Tetris.Models
{
    public class Figure
    {
        /// Матрица фигуры: 1 - блок, 0 - пустота
        public int[,] Shape { get; set; }

        public int X { get; set; }
        public int Y { get; set; }

        public Figure(int[,] shape)
        {
            Shape = shape;
            X = 0;
            Y = 0;
        }

        public int Width => Shape.GetLength(1);

        public int Height => Shape.GetLength(0);

        public void Rotate()
        {
            Shape = RotateMatrixClockwise(Shape);
        }

        public static int[,] GetRotated(int[,] matrix)
        {
            return RotateMatrixClockwise(matrix);
        }

        private static int[,] RotateMatrixClockwise(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] res = new int[cols, rows];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    res[c, rows - 1 - r] = matrix[r, c];
                }
            }

            return res;
        }
    }
}
