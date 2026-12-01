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
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-8.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-20.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-32.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-44.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-56.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-68.png"),
        GD.Load<CompressedTexture2D>("res://Assets/Sprites/Slice-108.png")
    };

    public Vector2 CellSize = new Vector2(64, 64);




    public void Initialize(int type)
    {
        cellType = (Globals.CellType)type;
    }


    public void UpdateTexture()
    {
        int row = (int)cellType;
        cellTexture.Texture = cellTextures[row];
    }

    public void DestroyMana(bool FinalPiece = false)
    {
        if(cellType == Globals.CellType.Empty)
        {
            return;
        }

        cellType = Globals.CellType.Empty;
        UpdateTexture();
        if(FinalPiece){ SendSignalImFinal(); }
    }

/// <summary>
/// respawns the mana from empty type to a new random type
/// </summary>
    public void RespawnMana()
    {
        if(cellType != Globals.CellType.Empty)
        {
            return;
        }
        var random = new Random();
        int type = random.Next(1, 6);
        cellType = (Globals.CellType)type;
        UpdateTexture();
    }

/// <summary>
/// resets the mana gem from any type to a new random type
/// </summary>
    public void ResetMana()
    {
        var random = new Random();
        int type = random.Next(1, 6);
        cellType = (Globals.CellType)type;
        UpdateTexture();
    }

    public async Task MoveManaToPostion(int x, int y, bool FinalPiece = false, bool validMove = true)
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
            cellTexture.Position = Vector2.Zero;
            UpdateTexture();
            if (FinalPiece){ SendSignalImFinal(); }
            return;
        }
    } 


    public void OnGuiInput(InputEvent @event)
    {
        if(@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            GameEvents.GameEventInstance.GridObjectClicked(new List<int> { x_posOngrid, y_posOngrid });
            GD.Print($"clicked cell at position ({x_posOngrid}, {y_posOngrid}) + celltype of clicked cell is {cellType}");
        }
    }

    private void SendSignalImFinal()
    {
        GameEvents.GameEventInstance.FinalPieceActed();
    }
}
