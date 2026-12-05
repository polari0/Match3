using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

public partial class GridManipulation : GridContainer
{
    // [Export]
    // public Grid grid;
    private GridObject selectedObject = null;

    [Export]
    public Vector2 GridSize {private set; get;} = new Vector2(0, 0);
    private GridObject[,] grid;

    private Vector2 CellSize = new Vector2(64, 64);

    [Export]
    public PackedScene GridObjectScene;

    private int Rows;

    public override void _Ready()
    {
        GameEvents.GameEventInstance.OnGridObjectClicked += GetClickedChildAtCoordinates;
        grid = new GridObject[(int)GridSize.X, (int)GridSize.Y];
        Columns = (int)GridSize.X;
        Rows = (int)GridSize.Y;
    }

    /// <summary>
    /// Initialized the grid by adding first randomized gridobjects into the gridcontainer and updating them to match the randomized celltype
    /// </summary>
    public async Task InitializeGrid()
    {
        var random = new Random();
        for (int x = 0; x < GridSize.X; x++)
        {
            for (int y = 0; y < GridSize.Y; y++)
            {
                GridObject gridObject = (GridObject)GridObjectScene.Instantiate();
                gridObject.CellSize = CellSize;
                AddChild(gridObject);
                gridObject.Initialize(random.Next(0, 6));
                gridObject.x_posOngrid = y;
                gridObject.y_posOngrid = x;
                gridObject.UpdateTexture();
                grid[x, y] = gridObject;
            }
        }
        
        ClearInitialMatches();
        
        if(!GridHasValidMatch()){ await ResetGrid(); }
    }


    /// <summary>
    /// simple function that clears initial matches without showing the player cascade effects since they are bugged. 
    /// </summary>
    private void ClearInitialMatches()
    {
        if (CheckForMatch3())
        {
            HashSet<GridObject> matchedPieces = FindMatches();
            if (matchedPieces.Count >= 3)
            {
                foreach(GridObject match in matchedPieces)
                {
                    match.ResetMana();
                }
                matchedPieces.Clear();
            }
        }
        if(CheckForMatch3()){ ClearInitialMatches(); }
    }

#region GridObject Selection
    /// <summary>
    /// Returns a child gridobject that was clicked at the given coordinates if one exists. 
    /// One should always exist tbh if you get the error message you fucked something up bad
    /// </summary>
    /// <param name="coordinates"></param>
    public void GetClickedChildAtCoordinates(List<int> coordinates)
    {
        int x = coordinates[0];
        int y = coordinates[1];
        var index = y * Columns + x;
        if (index >= 0 && index < GetChildCount())
        {
            var child = GetChild(index);
            selectedObject = child as GridObject;
        }
        else
        {
            GD.Print("In theory you should never get here if you did please contact the developer.");
            selectedObject = null;
        }
    }


    /// <summary>
    /// Return a gridobject at given x,y coordinates. If one exists.
    /// X and Y coordinates are reversed in gridcotainer since it is column based. So the index is calculated as follows index = y * Columns + x;
    /// Just to make sure we get correct child. 
    /// </summary>
    /// <param name="x">x coordinate</param>
    /// <param name="y">y coordinate</param>
    /// <returns></returns>
    private GridObject GetChildAtCoordinates(int x, int y)
    {
        GridObject childAtCoordinates;
        var index = y * Columns + x;
        if (index >= 0 && index < GetChildCount())
        {
            var child = GetChild(index);
            childAtCoordinates = child as GridObject;
            return childAtCoordinates;
        }
        else
        {
            selectedObject = null;
            return null;
        }
    }

/// <summary>
/// Gets a gridobject from the gridObject array instead of the gridcontainer usefull 
/// in some cases
/// </summary>
/// <param name="x">x coordinate of the object</param>
/// <param name="y">y coordinate of the object</param>
/// <param name="_grid">Grid you want to search by default it is the grid in class but can be specified</param>
/// <returns>a grid object at given coordinate values if one exists</returns>
    private GridObject GetGridObjectAtCoordinates(int x, int y, GridObject[,] _grid = null)
    {
        if(_grid == null)
            _grid = grid;

        GridObject gridObject;
        if (_grid[x, y] != null)
        {
            gridObject = _grid[x, y];
            return gridObject;
        }
        else 
            return null;
    }

/// <summary>
/// Returns all gridObjects in a given column on a grid
/// </summary>
/// <param name="columnNum">colum you want to retrieve</param>
/// <param name="_grid">by default the grid is the one specified in this class</param>
/// <returns>all objects in given column as an array</returns>
    private HashSet<GridObject> GetGridObjectsInColum(int columnNum, GridObject[,] _grid = null)
    {
        if(_grid == null)
            _grid = grid;
        
        HashSet<GridObject> result = new HashSet<GridObject>();
        if (columnNum < 0 || columnNum > Columns)
            return null;
        
        for(int i = 0; i < Rows; i++)
        {
            GridObject a = GetChildAtCoordinates(columnNum, i);
            result.Add(a);
        }
        return result;
    }

/// <summary>
/// Returns all gridObjects in a given row on a grid
/// </summary>
/// <param name="rowNum">colum you want to retrieve</param>
/// <param name="_grid">by default the grid is the one specified in this class</param>
/// <returns>all objects in given row as an array</returns>
    private HashSet<GridObject> GetGridObjectsInRow(int rowNum, GridObject[,] _grid = null)
    {
        if(_grid == null)
            _grid = grid;
        
        HashSet<GridObject> result = new HashSet<GridObject>();
        if (rowNum < 0 || rowNum > Rows)
            return null;
        
        for(int i = 0; i < Rows; i++)
        {
            GridObject a = GetChildAtCoordinates(i, rowNum);
            result.Add(a);
        }
        return result;
    }


    private HashSet<GridObject> GetGridObjectsInSquare(int xPos, int yPos, int range = 1)
    {
        HashSet<GridObject> result = new HashSet<GridObject>();
        GridObject target = GetGridObjectAtCoordinates(xPos, yPos);
        if (target != null)
        {
            for (int y = yPos - range; y <= yPos + range; y++)
            {
                for (int x = xPos - range; x <= xPos + range; x++)
                {
                    GridObject a = GetGridObjectAtCoordinates(x, y);
                    if(a != null)
                    {
                        result.Add(a);
                    }
                }
            }
        }
        
        return result;
    }


    private HashSet<GridObject> GetGridObjectsInXShape(int xPos, int yPos, int range = 1)
    {
        HashSet<GridObject> result = new HashSet<GridObject>();

        GridObject target = GetGridObjectAtCoordinates(xPos, yPos);
        if (target != null)
        {
            //Add to both directions 
            for (int i = 0 - range; i <= 0 + range; i++)
            {
                int x = selectedObject.x_posOngrid;
                int y = selectedObject.y_posOngrid;
                GridObject a = GetGridObjectAtCoordinates(x + i, y + i);
                GridObject b = GetGridObjectAtCoordinates(x + i, y - i);   
                if(a != null)
                    result.Add(a);
                if(b != null)
                    result.Add(b);
            }
        }

        return result;
    }

#endregion

#region GridObject Movement
    public override void _Process(double delta)
    {
        if (selectedObject != null)
        {
            if (Input.IsActionJustPressed("ButtonUp"))
            {
                TryMove(0, -1);
            }
            else if (Input.IsActionJustPressed("ButtonDown"))
            {
                TryMove(0, 1);
            }
            else if (Input.IsActionJustPressed("ButtonLeft"))
            {
                TryMove(-1, 0);
            }
            else if (Input.IsActionJustPressed("ButtonRight"))
            {
                TryMove(1, 0);
            }

            if (Input.IsActionJustPressed("HighLight1"))
            {
                HashSet<GridObject> objects = GetGridObjectsInColum(selectedObject.x_posOngrid);
                HighLigthSelected(objects);
            }
            if (Input.IsActionJustPressed("HighLight2"))
            {
                HashSet<GridObject> objects = GetGridObjectsInRow(selectedObject.y_posOngrid);
                HighLigthSelected(objects);
            }
            if (Input.IsActionJustPressed("HighLight3"))
            {
                HashSet<GridObject> objects = GetGridObjectsInSquare(selectedObject.x_posOngrid, selectedObject.y_posOngrid);
                HighLigthSelected(objects);
            }
            if (Input.IsActionJustPressed("HighLight4"))
            {
                HashSet<GridObject> objects = GetGridObjectsInXShape(selectedObject.x_posOngrid, selectedObject.y_posOngrid);
                HighLigthSelected(objects);
            }
        }
    }


    /// <summary>
    /// Tries to move the selected object in the specified direction (dx, dy).
    /// if the move is with in the bounds of the grid completes the move otherwise does nothing.
    /// </summary>
    /// <param name="dx">position delta along x-axis</param>
    /// <param name="dy">position delta along y-axis</param>
    private async Task TryMove(int dx = 0, int dy = 0)
    {
        if (selectedObject == null) return;
        if (selectedObject.x_posOngrid + dx < 0 || selectedObject.x_posOngrid + dx >= Columns ||
            selectedObject.y_posOngrid + dy < 0 || selectedObject.y_posOngrid + dy >= Rows)
        {
            return;
        }
        else 
        {
            var targetObject = GetChildAtCoordinates(selectedObject.x_posOngrid + dx, selectedObject.y_posOngrid + dy);

            if (targetObject != null && CheckSwappedIsValidMatch(selectedObject, targetObject))
            {
                selectedObject.MoveManaToPostion(dx, dy);
                await targetObject.MoveManaToPostion(-dx, -dy);
                SwapGridObjects(selectedObject, targetObject);
                
                HashSet<GridObject> mathches= FindMatches();
                SwapGridObjects(selectedObject, targetObject, true);
                await DestroySetOfPieces(mathches);
            }
            else if (targetObject != null && !CheckSwappedIsValidMatch(selectedObject, targetObject))
            {
                await selectedObject.MoveManaToPostion(dx, dy, false);
            }
        }
    } 
#region gridObject Manipulation 


    /// <summary>
    /// Swaps 2 adjacent gridobjects with each other. by swapping their cellTypes and updating their textures.
    /// </summary>
    /// <param name="obj1">Selected gridobject</param>
    /// <param name="obj2">Target gridobject</param>
    private void SwapGridObjects(GridObject obj1, GridObject obj2, bool IsMoved = false)
    {
        Globals.CellType obj1Type = obj1.cellType;
        Globals.CellType obj2Type = obj2.cellType;

        obj1.cellType = obj2Type;
        obj2.cellType = obj1Type;
        if (IsMoved)
        {
            obj1.UpdateTexture();
            obj2.UpdateTexture();   
        }
    }


    /// <summary>
    /// destroys set of pieces usually after a match but can do otherwise as well
    /// </summary>
    /// <param name="matchedPieces"></param>
    /// <returns></returns>
    private async Task DestroySetOfPieces(HashSet<GridObject> matchedPieces)
    {
        List<Task> tasks = new List<Task>();
        foreach (var piece in matchedPieces)
        {
            tasks.Add(piece.DestroyMana());
        }
        await Task.WhenAll(tasks);
        await MovePiecesDown();
    }

    private async Task RepopulateGrid()
    {
        GD.Print("repopulating the grid");
        List<Task> tasks = new List<Task>();
        foreach(GridObject gridObject in grid)
        {
            if(gridObject.cellType == Globals.CellType.Empty){ tasks.Add(gridObject.RespawnMana());}
        }
        updatGridTextures();
        await Task.WhenAll(tasks);
        await FoundMatch3();
        
        if(!GridHasValidMatch()){ await ResetGrid(); }
    }

    private async Task ResetGrid()
    {
        GD.Print("reseting the grid");
        foreach(GridObject gridObject in grid)
        {
            gridObject.ResetMana();
        }
        await FoundMatch3();
        
        if(!GridHasValidMatch()){ await ResetGrid(); }
    }

    private void updatGridTextures()
    {
        foreach(GridObject gridObject in grid)
        {
            gridObject.UpdateTexture();
        }
    }

    private async Task MovePiecesDown()
    {
        List<Task> movements = new List<Task>();
        for (int x = 0; x < Columns; x++)
        {
            for(int y = Rows - 1; y >= 0; y--)
            {
                GridObject a = GetChildAtCoordinates(x, y);
                if(a == null)
                {
                    return;
                }
                for (int k = y - 1; k >= 0; k--)
                {
                    if (a.cellType != Globals.CellType.Empty)
                    {
                        break;
                    }

                    GridObject b = GetChildAtCoordinates(x, k);
                    if(b == null)
                    {
                        break;
                    }
                    if(b.cellType != Globals.CellType.Empty)
                    {
                        movements.Add(b.MoveManaToPostion(0, y - k));
                        SwapGridObjects(a, b); 
                        GD.Print($"Moving {b.cellType} piece down to {a.y_posOngrid} from {b.y_posOngrid}");
                    }
                }
            } 
        }
        await Task.WhenAll(movements);

        await RepopulateGrid();
        

        await FoundMatch3();

    }


    private void HighLigthSelected(HashSet<GridObject> objects)
    {
        GD.Print("highlight");
        foreach (GridObject gridObject in objects)
        {
            gridObject.HighLight();
        }
    }
#endregion


#region GridMatches >=3
    /// <summary>
    /// Returns a has set of all the connected pieces with 3 or more connections 
    /// </summary>
    /// <param name="_Tempgrid">Pass this along if you want to check the grid pefore moving pieces.</param>
    /// <returns></returns>
    private HashSet<GridObject> FindMatches(GridObject[,] _Tempgrid = null)
    {
        HashSet<GridObject> matchedPieces = new();
        GridObject[,] Tempgrid;
        if(_Tempgrid == null)
        {
            Tempgrid = grid;
        }
        else
        {
            Tempgrid = _Tempgrid;
        }

        int width = grid.GetLength(0);
        int height = grid.GetLength(1);

        // Check horizontal matches
        for (int y = 0; y < height; y++)
        {
            int matchLength;

            for (int x = 0; x < width; x++)
            {
                GridObject current = Tempgrid[x, y];

                if (current == null || current.cellType == Globals.CellType.Empty)
                    continue;

                matchLength = 1;

                // Look ahead
                while (x + matchLength < width)
                {
                    GridObject next = Tempgrid[x + matchLength, y];

                    if (next == null || next.cellType == Globals.CellType.Empty || next.cellType != current.cellType)
                        break;

                    matchLength++;
                }

                // If 3 or more pieces match
                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        matchedPieces.Add(Tempgrid[x + i, y]);
                    }

                    // Skip already checked pieces
                    x += matchLength - 1;
                }
            }
        }

        // Check vertical matches
        for (int x = 0; x < width; x++)
        {
            int matchLength;

            for (int y = 0; y < height; y++)
            {
                GridObject current = Tempgrid[x, y];

                if (current == null || current.cellType == Globals.CellType.Empty)
                    continue;

                matchLength = 1;

                // Look ahead
                while (y + matchLength < height)
                {
                    GridObject next = Tempgrid[x, y + matchLength];

                    if (next == null || next.cellType == Globals.CellType.Empty || next.cellType != current.cellType)
                        break;

                    matchLength++;
                }

                // If 3 or more pieces match
                if (matchLength >= 3)
                {
                    for (int i = 0; i < matchLength; i++)
                    {
                        matchedPieces.Add(Tempgrid[x, y + i]);
                    }

                    y += matchLength - 1;
                }
            }
        }

        return matchedPieces;
    }


    private bool GridHasValidMatch()
    {
        HashSet<GridObject> matches = new();
        foreach (GridObject gridObject in grid)
        {
            for(int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    GridObject current = grid[x, y];
                    if (current == null || current.cellType == Globals.CellType.Empty)
                    {
                        continue;
                    }
                    // Check swap to the right
                        if (x + 1 < Columns)
                        {
                            GridObject right = grid[x + 1, y];

                            if (CheckSwappedIsValidMatch(current, right))
                                return true;
                        }

                        // Check swap downward
                        if (y + 1 < Rows)
                        {
                            GridObject below = grid[x, y + 1];

                            if (CheckSwappedIsValidMatch(current, below))
                                return true;
                            }
                }
            }
        }
        return false;
    }

    private async Task FoundMatch3()
    {
        if (CheckForMatch3())
        {
            HashSet<GridObject> matchedPieces = FindMatches();
            if (matchedPieces.Count >= 3)
            {
                await DestroySetOfPieces(matchedPieces);
                matchedPieces.Clear();
            }
        }
    }

    private bool CheckForMatch3()
    {
        HashSet<GridObject> matchedPieces = FindMatches();
        if (matchedPieces.Count >= 3)
        {
            return true;
        }
        else 
        { 
            return false;
        }
    }

#endregion

/// <summary>
/// Makes and returns a temporary grid with swapped pieces used for checking if move is legal or not
/// Code it self is not optimized
/// </summary>
/// <param name="dx">delta x for where the selected piece is moved</param>
/// <param name="dy">delta y for where the selected piece is moved</param>
/// <returns>temporary grid with 2 pieces swapped</returns>
    private bool CheckSwappedIsValidMatch(GridObject selected, GridObject target)
    {
        if(selected == null || target == null)
            return false;
        
        if(selected.cellType == Globals.CellType.Empty || target.cellType == Globals.CellType.Empty)
            return false;

        Globals.CellType obj1Type = selected.cellType;
        Globals.CellType obj2Type = target.cellType;

        try
        {
            
            selected.cellType = obj2Type;
            target.cellType = obj1Type;


            HashSet<GridObject> matches = FindMatches();


            return matches.Contains(selected) || matches.Contains(target); 
        }
        finally
        {
            selected.cellType = obj1Type;
            target.cellType = obj2Type;
        }
    }

#endregion


#region Destroy In Certain Pattern


    /// <summary>
    /// Destroys all Mana in a given row
    /// </summary>
    /// <param name="rowNum">Which row to destroy</param>
    public async void DestroyInRow(int rowNum)
    {
        HashSet<GridObject> inRow = GetGridObjectsInRow(rowNum);
        await DestroySetOfPieces(inRow);
    }


    /// <summary>
    /// Destroys all Mana in a given Column
    /// </summary>
    /// <param name="columnNum">Which column to destroy</param>
    public async void DestroyInColum(int columnNum)
    {
        HashSet<GridObject> inColumn = GetGridObjectsInColum(columnNum);
        await DestroySetOfPieces(inColumn);
    }


    /// <summary>
    /// Destroys all mana in square around given mana
    /// </summary>
    /// <param name="position">Position around which to destroy</param>
    /// <param name="range">Who lager the square should be I guess in most cases 1</param>
    public async Task DestroyInSquare(int x, int y, int range = 1)
    {
        HashSet<GridObject> inSquare = GetGridObjectsInSquare(x, y, range);
        await DestroySetOfPieces(inSquare);
    }


    public async Task DestroyInXShape(int x, int y, int range = 1)
    {
        HashSet<GridObject> inXShape = GetGridObjectsInXShape(x, y, range);
        await DestroySetOfPieces(inXShape);
    }
#endregion

   
    public override void _ExitTree()
    {
        GameEvents.GameEventInstance.OnGridObjectClicked -= GetClickedChildAtCoordinates;
    }
}
