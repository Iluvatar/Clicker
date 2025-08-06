using Godot;
using System;

public partial class RoomFloor : RoomBase
{
    private AnimationPlayer _player;

    public override void _Ready()
    {
        _player = GetNode<AnimationPlayer>("AnimationPlayer");
        ConnectRoomChange("Areas/MoveUp", "RoomNorth");
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomFloorDrainFilled", "false");
        State.Ensure("roomFloorKeyTaken", "false");
    }

    protected override void InitState()
    {
        OnEmptyText("Areas/Drain", "The drain is too small to reach through");

        OnEmptyUse("Areas/Key", () => {
            Inventory.AddItem(Item.Id.Key2);
            State["roomFloorKeyTaken"] = "true";
            Hide("Areas/Key");
            Hide("Sprites/Key");
        });

        OnItemUse(Item.Id.WaterJug, "Areas/Drain", () => {
            State["roomFloorDrainFilled"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/Drain");
            Show("Areas/Key");
            raiseWaterLevel();
        });

        if (State["roomFloorDrainFilled"] == "true")
        {
            Hide("Areas/Drain");
            _player.Play("raiseWater");
            _player.Seek(_player.CurrentAnimationLength, true);
        }
        else
        {
            Hide("Areas/Key");
        }

        if (State["roomFloorKeyTaken"] == "true")
        {
            Hide("Areas/Key");
            Hide("Sprites/Key");
        }
    }

    private void raiseWaterLevel()
    {
        _player.Play("raiseWater");
        AudioEngine.PlaySound(AudioEngine.Sound.WaterPour);
    }
}
