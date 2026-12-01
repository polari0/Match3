using Godot;
using System;
using System.ComponentModel;
using System.Collections.Generic;

public sealed class GameEvents
{

    private static readonly Lazy<GameEvents> lazy = new Lazy<GameEvents>(() => new GameEvents());

    public static GameEvents GameEventInstance {get { return lazy.Value;} }

    private GameEvents(){}

    public event Action? OnSceneChanged;

    public event Action? OnGameSaved;

    public event Action? OnGameLoaded;

    public event Action<List<int>> OnGridObjectClicked;

    public event Action OnFinalPieceActed;

    public event Action OnMovePiecesDown;

    public void SceneChanged()
    {
        OnSceneChanged?.Invoke();
    }

    public void GameSaved()
    {
        OnGameSaved?.Invoke();
    }

    public void GameLoaded()
    {
        OnGameLoaded?.Invoke();
    }

    public void GridObjectClicked(List<int> coordinates)
    {
        OnGridObjectClicked?.Invoke(coordinates);
    }

    public void FinalPieceActed()
    {
        OnFinalPieceActed.Invoke();
    }

    public void MovePiecesDown()
    {
        OnMovePiecesDown.Invoke();
    }
}
