using UnityEngine;

public class LineIndicator : MonoBehaviour
{
    public int[,] line_data = new int[9, 9]
    {
        { 0, 1, 2,  3, 4, 5,  6, 7, 8 },
        { 9,10,11, 12,13,14, 15,16,17 },
        { 18,19,20, 21,22,23, 24,25,26 },


        { 27,28,29, 30,31,32, 33,34,35 },
        { 36,37,38, 39,40,41, 42,43,44 },
        { 45,46,47, 48,49,50, 51,52,53 },


        { 54,55,56, 57,58,59, 60,61,62 },
        { 63,64,65, 66,67,68, 69,70,71 },
        { 72,73,74, 75,76,77, 78,79,80 }
    };

    public int[,] square_data = new int[9, 9]
    {
        { 0, 1, 2,  3, 4, 5,  6, 7, 8 },
        { 9,10,11, 12,13,14, 15,16,17 },
        { 18,19,20, 21,22,23, 24,25,26 },


        { 27,28,29, 30,31,32, 33,34,35 },
        { 36,37,38, 39,40,41, 42,43,44 },
        { 45,46,47, 48,49,50, 51,52,53 },


        { 54,55,56, 57,58,59, 60,61,62 },
        { 63,64,65, 66,67,68, 69,70,71 },
        { 72,73,74, 75,76,77, 78,79,80 }
    };

    [HideInInspector] public int[] columnIndexes = new int[9]
    {
        0, 1, 2, 3, 4, 5, 6, 7, 8
    };

    private (int, int) GetSquarePosition(int squareIndex)
    {
        int pos_row = -1;
        int pos_col = -1;

        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (square_data[row, col] == squareIndex)
                {
                    return (row, col);
                }
            }
        }
        return (pos_row, pos_col); // Return -1, -1 if not found
    }

    public int[] GetVerticalLine(int column)
    {
        int[] verticalLine = new int[9];
        var square_position_col = GetSquarePosition(column).Item2;
        for (int row = 0; row < 9; row++)
        {
            verticalLine[row] = line_data[row, square_position_col];
        }
        return verticalLine;
    }

    public int GetGridSquareIndex(int square)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (square_data[row, col] == square)
                {
                    return row;
                }
            }
        }
        return -1; // Return -1 if not found
    }
}
