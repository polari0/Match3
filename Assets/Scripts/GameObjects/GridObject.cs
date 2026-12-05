using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class GridObject : Control
{

    
    public int x_posOngrid;
    
    public int y_posOngrid;

    [Export]
    public TextureRect cellTexture;
    
    [Export]
    public Globals.CellType cellType;

    public List<CompressedTexture2D> cellTextures = new List<CompressedTexture2D>()
    {
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-8.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-20.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-32.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-44.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-56.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-68.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/ManaSprites/Slice-108.png")
    };

    public Vector2 CellSize = new Vector2(64, 64);




    public void Initialize(int type)
    {
        cellType = (Globals.CellType)type;
    }

    /// <summary>
    /// Updates the cell texture based on current 
    /// </summary>
    public void UpdateTexture()
    {
        int row = (int)cellType;
        cellTexture.Texture = cellTextures[row];
        //cellTexture.Position = Vector2.Zero;
        cellTexture.Modulate = new Color("#ffffff");
    }


    /// <summary>
    /// fades mana out of existence by changing alfa value to 0 over time mana then changes it's type to empty making it also have empty texture
    /// </summary>
    public async Task DestroyMana()
    {
        if(cellType == Globals.CellType.Empty)
        {
            return;
        }
        Tween tween = cellTexture.CreateTween();

        Color color = cellTexture.Modulate;
        tween.TweenProperty(cellTexture, "modulate", new Color("#ffffff00"), 0.2);
        await ToSignal(tween, "finished");
        cellType = Globals.CellType.Empty;
        UpdateTexture();
    }

/// <summary>
/// respawns the mana from empty type to a new random type
/// </summary>
    public async Task RespawnMana()
    {
        if(cellType != Globals.CellType.Empty)
        {
            return;
        }
        Tween tween = cellTexture.CreateTween();
        Color color = cellTexture.Modulate;
        var random = new Random();
        int type = random.Next(0, 6);
        cellType = (Globals.CellType)type;
        UpdateTexture();
        tween.TweenProperty(cellTexture, "modulate", new Color("#ffffff"), 0.2);
        await ToSignal(tween, "finished");
    }

/// <summary>
/// resets the mana gem from any type to a new random type
/// </summary>
    public void ResetMana()
    {

        var random = new Random();
        int type = random.Next(0, 6);
        cellType = (Globals.CellType)type;
        UpdateTexture();
    }


    /// <summary>
    /// Moves mana to given x,y position on a grid in most cases one to any cardinal direction
    /// </summary>
    /// <param name="x">x position where the mana should move</param>
    /// <param name="y">y position where the mana should move</param>
    /// <param name="validMove">by default the move is valid if it is not moves the mana to given position and back</param>
    /// <returns></returns>
    public async Task MoveManaToPostion(int x, int y, bool validMove = true)
    {
        Tween tween = GetTree().CreateTween();

        if (validMove == false)
        {
            tween.TweenProperty(cellTexture, "position", new Vector2(cellTexture.Position.X + x * CellSize.X, cellTexture.Position.Y + y * CellSize.Y), 0.5f).SetTrans(Tween.TransitionType.Sine);
            tween.TweenProperty(cellTexture, "position", Vector2.Zero, 0.5f).SetTrans(Tween.TransitionType.Sine);
        }
        else
        {
            tween.TweenProperty(cellTexture, "position", new Vector2(cellTexture.Position.X + x * CellSize.X, cellTexture.Position.Y + y * CellSize.Y), 0.5f).SetTrans(Tween.TransitionType.Sine);
            await ToSignal(tween, "finished");
            UpdateTexture();
            cellTexture.Position = Vector2.Zero;
        }
    } 

    public void HighLight()
    {
        cellTexture.GetChild<TextureRect>(0).Visible = true;
    }

    /// <summary>
    /// simply sends a signal withthe mana's positon on grid should never be called outside of the event call from the node it self
    /// </summary>
    /// <param name="event"></param>
    public void OnGuiInput(InputEvent @event)
    {
        if(@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            GameEvents.GameEventInstance.GridObjectClicked(new List<int> { x_posOngrid, y_posOngrid });
            GD.Print($"clicked cell at position ({x_posOngrid}, {y_posOngrid}) + celltype of clicked cell is {cellType}");
        }
    }
}
