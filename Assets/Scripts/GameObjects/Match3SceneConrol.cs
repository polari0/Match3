using Godot;
using System;

public partial class Match3SceneConrol : Control
{

    [Export]
    public GridManipulation GridContainer;

    public override void _Ready()
    {
        GridContainer.InitializeGrid();
    }

}
