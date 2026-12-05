using Godot;
using System;

public partial class CharacterStatBar : Node
{
    
    [Export]
    public Label text;

    public void Initialize()
    {
        text.Text = (String)GetMeta("StatName");
    }

}
