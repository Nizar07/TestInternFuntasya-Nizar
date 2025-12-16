using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class Grid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public ShapeStorage shapeStorage;
    public int columns = 0;
    public int rows = 0;
    public float squaresGap = 0.1f;
    public GameObject gridSquare;
    public Vector2 startPosition = new Vector2(0.0f, 0.0f);
    public float squareScale = 0.5f;
    public float everySquareOffset = 0.0f;
    public SquareTextureData squareTextureData;

    private Vector2 _offset = new Vector2(0.0f, 0.0f);
    private List<GameObject> _gridSquares = new List<GameObject>();

    private LineIndicator _lineIndicator;

    private Config.SquareColor currentActiveSquareColor_ = Config.SquareColor.NotSet;
    private List<Config.SquareColor> colorsInTheGrid = new List<Config.SquareColor>();
    private void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor += OnUpdateSquareColor;
    }

    private void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor -= OnUpdateSquareColor;
    }

    void Start()
    {
        _lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();   
        currentActiveSquareColor_ = squareTextureData.activeSquareTextures[0].squareColor;        
    }

    private void OnUpdateSquareColor(Config.SquareColor color)
    {
        currentActiveSquareColor_ = color;
    }    

    private List<Config.SquareColor> GetAllSquareColorsInTheGrid()
    {
        var colors = new List<Config.SquareColor>();

        foreach (var square in _gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();
            if (gridSquare.SquareOccupied)
            {
                var color = gridSquare.GetCurrentColor();
                if (colors.Contains(color) == false)
                {
                    colors.Add(color);
                }
            }
        }    

        return colors;    
    }

    private void CreateGrid()
    {
        SpawnGridSquares();
        SetGridSquaresPositions();
    }

    private void SpawnGridSquares()
    {
        //0, 1, 2, 3, 4,
        //5, 6, 7, 8, 9

        int square_index = 0;

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                _gridSquares.Add(Instantiate(gridSquare) as GameObject);
                
                _gridSquares[_gridSquares.Count - 1].GetComponent<GridSquare>().squareIndexX = square_index;
                _gridSquares[_gridSquares.Count - 1].transform.SetParent(this.transform);
                _gridSquares[_gridSquares.Count - 1].transform.localScale = new Vector3(squareScale, squareScale, squareScale);
                _gridSquares[_gridSquares.Count - 1].GetComponent<GridSquare>().SetImage(_lineIndicator.GetGridSquareIndex(square_index) % 2 == 0);
                square_index++;
            }
        }
    }

    private void SetGridSquaresPositions()
    {
        // Set positions for all grid squares
        int column_number = 0;
        int row_number = 0;
        Vector2 square_gap_number = new Vector2(0, 0);
        bool row_moved = false;

        var square_rect = _gridSquares[0].GetComponent<RectTransform>();

        _offset.x = square_rect.rect.width * square_rect.transform.localScale.x + everySquareOffset;
        _offset.y = square_rect.rect.height * square_rect.transform.localScale.y + everySquareOffset;
    
        foreach (GameObject square in _gridSquares)
        {
            if (column_number + 1 > columns)
            {
                square_gap_number.x = 0;
                column_number = 0;
                row_number++;
                row_moved = false;
            }

            var pos_x_offset = _offset.x * column_number + (square_gap_number.x * squaresGap);
            var pos_y_offset = _offset.y * row_number + (square_gap_number.y * squaresGap);

            if (column_number > 0 && column_number % 3 == 0)
            {
                square_gap_number.x++;
                pos_x_offset += squaresGap;
            }

            if (row_number > 0 && row_number % 3 == 0 && row_moved == false)
            {
                row_moved = true;
                square_gap_number.y++;
                pos_y_offset += squaresGap;
            }

            square.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                startPosition.x + pos_x_offset,
                startPosition.y - pos_y_offset
            );

            square.GetComponent<RectTransform>().localPosition = new Vector3(
                startPosition.x + pos_x_offset,
                startPosition.y - pos_y_offset, 0.0f
            );

            column_number++;
        }
    }

    private void CheckIfShapeCanBePlaced()
    {
        var squareIndexes = new List<int>();

        foreach (var square in _gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();

            if (gridSquare.Selected && !gridSquare.SquareOccupied)
            {
                squareIndexes.Add(gridSquare.squareIndexX);
                gridSquare.Selected = false;
                Debug.Log("Can place shape here");
            }
            else
            {
                Debug.Log("Cannot place shape here");
            }
        }

        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return;

        if (currentSelectedShape.TotalSquareNumber == squareIndexes.Count)
        {
            foreach (var squareIndex in squareIndexes)
            {
                _gridSquares[squareIndex].GetComponent<GridSquare>().PlaceShapeOnBoard(currentActiveSquareColor_);
            }

            var shapeLeft = 0;

            foreach (var shape in shapeStorage.shapeList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapeLeft++;
                }
            }

            if (shapeLeft > 0)
            {
                GameEvents.RequestNewShapes();
            }
            else
            {
                GameEvents.SetShapeInactive();
            }

            CheckIfCompletedLine();
        }
        else
        {
            GameEvents.MoveShapeToStartPosition();
            Debug.Log("Shape placement failed.");
        }
    }

    private void CheckIfCompletedLine()
    {
        List<int[]> completedColumns = new List<int[]>();

        foreach (var columns in _lineIndicator.columnIndexes)
        {
            completedColumns.Add(_lineIndicator.GetVerticalLine(columns));
        }

        for (var row = 0; row < 9 ; row++)
        {
            List<int> rowToClear = new List<int>(9);

            for (var index = 0; index < 9; index++)
            {
                rowToClear.Add(_lineIndicator.line_data[row, index]);
            }

            completedColumns.Add(rowToClear.ToArray());
        }

        for (var square = 0; square < 9; square++)
        {
            List<int> squaresToClear = new List<int>(9);

            for (var index = 0; index < 9; index++)
            {
                squaresToClear.Add(_lineIndicator.line_data[square, index]);
            }

            completedColumns.Add(squaresToClear.ToArray());
        }

        colorsInTheGrid = GetAllSquareColorsInTheGrid();

        var completedLines = CheckIfSquaresAreCompleted(completedColumns);
    
        if (completedLines >= 2)
        {   
            GameEvents.ShowWinWriting();
        }

        var totalScore = completedLines * 10;
        var bonusScores = ShouldPlayColorBonusAnimation(); 
        GameEvents.AddScores(totalScore + bonusScores);
        CheckIfPlayerLost();
    }

    private int ShouldPlayColorBonusAnimation()
    {
        var colorsInTheGridAfterLineRemoved = GetAllSquareColorsInTheGrid();
        Config.SquareColor colorToPlayBonusFor = Config.SquareColor.NotSet;

        foreach (var squareColor in colorsInTheGrid)
        {
            if (colorsInTheGridAfterLineRemoved.Contains(squareColor) == false)
            {
                colorToPlayBonusFor = squareColor;
            }
        }

        if (colorToPlayBonusFor == Config.SquareColor.NotSet)
        {
            Debug.Log("Cannot find color for bonu");
            return 0;
        }            

        if (colorToPlayBonusFor == currentActiveSquareColor_)
        {
            return 0;
        }   

        GameEvents.ShowBonusScreen(colorToPlayBonusFor);

        return 50;
    }

    private int CheckIfSquaresAreCompleted(List<int[]> data)
    {
        List<int[]> squaresToClear = new List<int[]>();

        var linesCompleted = 0;

        foreach (var line in data)
        {
            var isLineCompleted = true;

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                if (comp.SquareOccupied == false)
                {
                    isLineCompleted = false;
                    break;
                }
            }

            if (isLineCompleted)
            {
                squaresToClear.Add(line);
                linesCompleted++;
            }
        }

        foreach (var line in squaresToClear)
        {
            var completed = false;
            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.Deactivate();
                completed = true;
            }

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.ClearOccupied();
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        return linesCompleted;
    }

    private void CheckIfPlayerLost()
    {
        var validShapes = 0;

        for (var index = 0; index < shapeStorage.shapeList.Count; index++)
        {
            var isShapeActive = shapeStorage.shapeList[index].IsAnyOfShapeSquareActive();
            if (CheckIfCanPlaceGrid(shapeStorage.shapeList[index]) && isShapeActive)
            {
                shapeStorage.shapeList[index]?.ActivateShape();
                validShapes++;
            }
        }

        if (validShapes == 0)
        {
            GameEvents.GameOver(false);
            Debug.Log("Game Over");
        }
    }

    private bool CheckIfCanPlaceGrid(Shape currentShape)
    {
        var currentShapeData = currentShape.CurrentShapeData;
        var shapeColumns = currentShapeData.columns;
        var shapeRows = currentShapeData.rows;

        List<int> shapeSquareIndexes = new List<int>();
        var squareIndex = 0;

        for (var rowIndex = 0; rowIndex < shapeRows; rowIndex++)
        {
            for (var columnIndex = 0; columnIndex < shapeColumns; columnIndex++)
            {
                if (currentShapeData.board[rowIndex].column[columnIndex])
                {
                    shapeSquareIndexes.Add(squareIndex);
                }
                squareIndex++;
            }
        }

        if (currentShape.TotalSquareNumber != shapeSquareIndexes.Count)
        {
            Debug.Log("Cannot place shape here - mismatch in square count.");
        }

        var squareList = GetAllSquaresCombination(shapeColumns, shapeRows);

        bool canPlaceShape = false;

        foreach (var number in squareList)
        {
            bool canPlaceThisCombination = true;

            foreach (var shapeSquareIndex in shapeSquareIndexes)
            {
                var gridSquareIndex = number[shapeSquareIndex];
                var gridSquareComp = _gridSquares[gridSquareIndex].GetComponent<GridSquare>();

                if (gridSquareComp.SquareOccupied)
                {
                    canPlaceThisCombination = false;
                }
            }

            if (canPlaceThisCombination)
            {
                canPlaceShape = true;
            }
        }
        return canPlaceShape;
    }

    private List<int[]> GetAllSquaresCombination(int columns, int rows)
    {
        var squareList = new List<int[]>();
        var lastColumnIndex = 0;
        var lastRowIndex = 0;

        int safeIndex = 0;

        while (lastRowIndex + (rows - 1) < 9)
        {
            var rowData = new List<int>();

            for (var row = lastRowIndex; row < lastRowIndex + rows; row++)
            {
                for (var column = lastColumnIndex; column < lastColumnIndex + columns; column++)
                {
                    rowData.Add(_lineIndicator.line_data[row, column]);
                }
            }

            squareList.Add(rowData.ToArray());

            lastColumnIndex++;

            if (lastColumnIndex + (columns - 1) >= 9)
            {
                lastColumnIndex = 0;
                lastRowIndex++;
            }

            safeIndex++;
            if (safeIndex > 1000)
            {
                break;
            }
        }

        return squareList;
    }
}

