using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class CharacterInfo : Control
{
    
    [Export]
    public TextureRect characterArt;

    [Export]
    public Label characterName;

    public Dictionary<String, CharacterStatBar> Stats = new Dictionary<string, CharacterStatBar>();



    public override void _Ready()
    {
        Initialize();
    }

    public void Initialize()
    {
        VBoxContainer vBox = GetNode<VBoxContainer>("%Stats");
        foreach(CharacterStatBar child in vBox.GetChildren())
        {
            Stats.TryAdd((string)child.GetMeta("StatName"), (CharacterStatBar)child); 
            child.Initialize();
        }
    }


}
