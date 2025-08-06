using Godot;
using System;

public partial class Main : Node2D
{
    private Node _roomContainer;
    private GameState _state;
    private AudioEngine _audioEngine;
    private Inventory _inventory;
    private Menu _menu;
    private RoomBase _currentRoom;
    private bool _gameStarted = false;
    private bool _onFinalScene = false;

    public override void _Ready()
    {
        _roomContainer = GetNode<Node2D>("CurrentRoom");
        _audioEngine = GetNode<AudioEngine>("AudioEngine");
        _inventory = GetNode<Inventory>("Inventory");
        _menu = GetNode<Menu>("Menu");
        _menu.Initialize(_audioEngine);
        manageMenuBackgroundSound();

        _menu.StartGame += StartGame;
    }

    public async void StartGame()
    {
        _state = new();
        stateInit();
        _inventory.Initialize(_audioEngine);
        _audioEngine.StopSound(AudioEngine.Sound.MenuBackground);
        _audioEngine.PlaySound(AudioEngine.Sound.Transition);

        GetNode<ColorRect>("InventoryBackground").Visible = true;
        manageGameBackgroundSound();
        _menu.Visible = false;
        _gameStarted = true;

        await ToSignal(GetTree().CreateTimer(.5), Timer.SignalName.Timeout);
        LoadRoom("RoomNorth");
    }

    public void LoadRoom(String roomName)
    {
        if (_currentRoom != null)
        {
            _currentRoom.QueueFree();
        }

        var newScene = GD.Load<PackedScene>($"res://{roomName}.tscn");
        _currentRoom = newScene.Instantiate<RoomBase>();
        _roomContainer.AddChild(_currentRoom);
        _currentRoom.Initialize(_state, _inventory, _audioEngine);

        _currentRoom.RoomChange += onRoomChange;
        _currentRoom.StartFinalScene += onFinalScene;
        _currentRoom.EndGame += onEndGame;
    }

    private void onRoomChange(String newRoomName)
    {
        _audioEngine.OnRoomChange();
        LoadRoom(newRoomName);
        Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
    }

    private void stateInit()
    {
        var rand = new Random();
        var digit1 = rand.Next(9) + 1;
        var digit2 = rand.Next(9) + 1;
        var digit3 = rand.Next(9) + 1;
        var digit4 = rand.Next(9) + 1;
        _state["roomEastCorrectSafeCode"] = $"{digit1}{digit2}{digit3}{digit4}";
    }

    private async void manageMenuBackgroundSound()
    {
        await ToSignal(GetTree().CreateTimer(3), Timer.SignalName.Timeout);
        if (!_gameStarted)
        {
            _audioEngine.PlaySound(AudioEngine.Sound.MenuBackground, 0, true);
        }
    }

    private async void manageGameBackgroundSound()
    {
        _audioEngine.StopSound(AudioEngine.Sound.MenuBackground);
        await ToSignal(GetTree().CreateTimer(15), Timer.SignalName.Timeout);
        while (!_onFinalScene)
        {
            await _audioEngine.PlaySound(AudioEngine.Sound.Background1);
            await ToSignal(GetTree().CreateTimer(30), Timer.SignalName.Timeout);
        }
    }

    private void onFinalScene()
    {
        _onFinalScene = true;
        _audioEngine.StopSound(AudioEngine.Sound.Background1);
    }

    private void onEndGame()
    {
        _currentRoom.QueueFree();
        _currentRoom = null;
        _inventory.ClearItems();
        _menu.Visible = true;
        GetNode<ColorRect>("InventoryBackground").Visible = false;
        _gameStarted = false;
        _onFinalScene = false;
        manageMenuBackgroundSound();
    }
}
