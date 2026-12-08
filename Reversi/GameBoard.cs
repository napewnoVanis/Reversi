using System;
using System.Collections.Generic;
using System.Text;

namespace Reversi
{
    public enum Cell
    {
        Empty,
        Black,
        White
    }
    public enum Direction
    {
        None,
        Left,
        Right,
        Up,
        Down,
        DiagonalLU,
        DiagonalLD,
        DiagonalRU,
        DiagonalRD
    }
    internal class GameBoard
    {
        private Cell[,] board;
        public Cell this[int x, int y] => board[x, y];
        public GameBoard()
        {
            board = new Cell[8, 8];
            board[3, 3] = Cell.White;
            board[4, 4] = Cell.White;
            board[3, 4] = Cell.Black;
            board[4, 3] = Cell.Black;
        }
        public List<Direction> CanPlace(int x, int y, Cell color)
        {
            if(color == Cell.Empty || x > 7 || y > 7 || x <0 || y < 0 || board[x,y]!=Cell.Empty) return [];
            List<Direction> directions = new List<Direction>();
            HorizontalCheck(x, y, color, directions);
            VerticalCheck(x, y, color, directions);
            DiagonalCheck(x, y, color, directions);
            return directions;
        }
        private void HorizontalCheck(int x, int y, Cell color, List<Direction> directions)
        {
            if (x < 6) for (int i = x + 1; i < 8; i++)
            {
                if (board[i, y] == Cell.Empty || (board[i, y] == color && i == x + 1)) break;
                else if (board[i, y] == color)
                {
                    directions.Add(Direction.Right);
                    break;
                }
            }
            if (x > 1) for (int i = x - 1; i >= 0; i--)
            {
                if (board[i, y] == Cell.Empty || (board[i, y] == color && i == x - 1)) break;
                else if (board[i, y] == color)
                {
                    directions.Add(Direction.Left);
                    break;
                }
            }
        }
        private void VerticalCheck(int x, int y, Cell color, List<Direction> directions)
        {
            if (y < 6) for (int i = y + 1; i < 8; i++)
            {
                if (board[x, i] == Cell.Empty || (board[x, i] == color && i == y + 1)) break;
                else if (board[x, i] == color)
                {
                    directions.Add(Direction.Down);
                    break;
                }
            }
            if (y > 1) for (int i = y - 1; i >= 0; i--)
            {
                if (board[x, i] == Cell.Empty || (board[x, i] == color && i == y - 1)) break;
                else if (board[x, i] == color)
                {
                    directions.Add(Direction.Up);
                    break;
                }
            }

        }
        private void DiagonalCheck(int x, int y, Cell color, List<Direction> directions) 
        {
            if (x<6 && y < 6)
            {
                for(int i = x + 1, j = y + 1; i < 8 && j < 8; i++, j++)
                {
                    if (board[i, j] == Cell.Empty || (board[i, j] == color && i == x + 1 && j == y + 1)) break;
                    else if (board[i, j] == color)
                    {
                        directions.Add(Direction.DiagonalRD);
                        break;
                    }
                }
            }
            if (x < 6 && y > 1)
            {
                for (int i = x + 1, j = y - 1; i < 8 && j >= 0; i++, j--)
                {
                    if (board[i, j] == Cell.Empty || (board[i, j] == color && i == x + 1 && j == y - 1)) break;
                    else if (board[i, j] == color)
                    {
                        directions.Add(Direction.DiagonalRU);
                        break;
                    }
                }
            }
            if (x > 1 && y > 1)
            {
                for (int i = x - 1, j = y - 1; i >= 0 && j >= 0; i--, j--)
                {
                    if (board[i, j] == Cell.Empty || (board[i, j] == color && i == x - 1 && j == y - 1)) break;
                    else if (board[i, j] == color)
                    {
                        directions.Add(Direction.DiagonalLU);
                        break;
                    }
                }
            }
            if (x > 1 && y < 6)
            {
                for (int i = x - 1, j = y + 1; i >= 0 && j < 8; i--, j++)
                {
                    if (board[i, j] == Cell.Empty || (board[i, j] == color && i == x - 1 && j == y + 1)) break;
                    else if (board[i, j] == color)
                    {
                        directions.Add(Direction.DiagonalLD);
                        break;
                    }
                }
            }
        }
        public void Place(int x, int y, Cell color)
        {
            List<Direction> directions = CanPlace(x,y,color);
            if (directions.Count == 0) return;
            board[x, y] = color;
            Cell opposite = color == Cell.White ? Cell.Black : Cell.White;
            foreach (Direction dir in directions)
            {
                switch (dir)
                {
                    case Direction.Left:
                        for (int i = x - 1; i >= 0; i--)
                        {
                            if (board[i, y] == color) break;
                            board[i, y] = color;
                        }
                        break;
                    case Direction.Right:
                        for (int i = x + 1; i < 8; i++)
                        {
                            if (board[i,y] == color) break;
                            board[i, y] = color;
                        }
                            break;
                    case Direction.Down:
                        for (int i = y + 1; i < 8; i++)
                        {
                            if (board[x, i] == color) break;
                            board[x, i] = color;
                        }
                        break;
                    case Direction.Up:
                        for (int i = y - 1; i >= 0; i--)
                        {
                            if (board[x, i] == color) break;
                            board[x, i] = color;
                        }
                        break;
                    case Direction.DiagonalRD:
                        for (int i = x + 1, j = y + 1; i < 8 && j < 8; i++, j++)
                        {
                            if (board[i, j] == color) break;
                            board[i, j] = color;
                        }
                            break;
                    case Direction.DiagonalRU:
                        for (int i = x + 1, j = y - 1; i < 8 && j >= 0; i++, j--)
                        {
                            if (board[i, j] == color) break;
                            board[i, j] = color;
                        }
                        break;
                    case Direction.DiagonalLU:
                        for (int i = x - 1, j = y - 1; i >= 0 && j >= 0; i--, j--)
                        {
                            if (board[i, j] == color) break;
                            board[i, j] = color;
                        }
                        break;
                    case Direction.DiagonalLD:
                        for (int i = x - 1, j = y + 1; i >= 0 && j < 8; i--, j++)
                        {
                            if (board[i, j] == color) break;
                            board[i, j] = color;
                        }
                        break;
                }
            }
        }
    }
}
