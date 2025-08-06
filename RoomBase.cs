using Godot;
using System;
using System.Threading.Tasks;

public partial class RoomBase : Node2D
{
    [Signal]
    public delegate void RoomChangeEventHandler(String newRoomName);

    [Signal]
    public delegate void StartFinalSceneEventHandler();

    [Signal]
    public delegate void EndGameEventHandler();

    protected GameState State;
    protected Inventory Inventory;
    protected AudioEngine AudioEngine;

    protected virtual void SetDefaults() {}

    protected virtual void InitState() {}

    public void Initialize(GameState state, Inventory inventory, AudioEngine audioEngine)
    {
        State = state;
        Inventory = inventory;
        AudioEngine = audioEngine;
        SetDefaults();
        InitState();
    }

    protected void Hide(String path)
    {
        GetNode<Node2D>(path).Visible = false;
    }

    protected void Show(String path)
    {
        GetNode<Node2D>(path).Visible = true;
    }

    protected void ConnectRoomChange(
        String areaPath,
        String nextRoom,
        AudioEngine.Sound sound=AudioEngine.Sound.RoomChange
    )
    {
        var area = GetNode<ClickableArea>(areaPath);
        area.Clicked += () => {
            EmitSignal(SignalName.RoomChange, nextRoom);
            if (sound != AudioEngine.Sound.None)
            {
                AudioEngine.PlaySound(sound);
            }
        };
    }

    protected void OnItemUse(Item.Id itemId, String areaPath, Action f)
    {
        GetNode<ClickableArea>(areaPath).Clicked += () => {
            if (Inventory.ActiveItem?.ItemId == itemId)
            {
                f();
            }
        };
    }

    protected void OnEmptyUse(String areaPath, Action f)
    {
        GetNode<ClickableArea>(areaPath).Clicked += () => {
            if (Inventory.ActiveItem == null)
            {
                f();
            }
        };
    }

    protected void ShowMessage(String message)
    {
        Inventory.DisplayMessage(message);
    }

    protected void OnItemText(Item.Id itemId, String areaPath, String message)
    {
        OnItemUse(itemId, areaPath, () => ShowMessage(message));
    }

    protected void OnEmptyText(String areaPath, String message)
    {
        OnEmptyUse(areaPath, () => ShowMessage(message));
    }

    protected async Task Sleep(double time)
    {
        await ToSignal(GetTree().CreateTimer(time), Timer.SignalName.Timeout);
    }
}
