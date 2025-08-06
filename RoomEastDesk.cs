using Godot;
using System;

public partial class RoomEastDesk : RoomBase
{
    private AnimationPlayer _player;

    public override void _Ready()
    {
        _player = GetNode<AnimationPlayer>("AnimationPlayer");
        ConnectRoomChange("Areas/MoveBack", "RoomEast", AudioEngine.Sound.None);
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomEastDeskKeyTaken", "false");
        State.Ensure("roomEastDeskBulbTaken", "false");
        State.Ensure("roomEastDeskKnifeTaken", "false");
    }

    protected override void InitState()
    {
        Hide("Areas/Knife");

        OnEmptyUse("Areas/Key", () => {
            Inventory.AddItem(Item.Id.Key1);
            State["roomEastDeskKeyTaken"] = "true";
            Hide("Areas/Key");
            Hide("Sprites/Key");
        });

        OnEmptyUse("Areas/Bulb", () => {
            Inventory.AddItem(Item.Id.Bulb);
            State["roomEastDeskBulbTaken"] = "true";
            Hide("Areas/Bulb");
            Hide("Sprites/Bulb");
        });

        OnEmptyUse("Areas/Knife", () => {
            Inventory.AddItem(Item.Id.Knife);
            State["roomEastDeskKnifeTaken"] = "true";
            Hide("Areas/Knife");
            Hide("Sprites/Drawer/Knife");
        });

        OnEmptyUse("Areas/ClosedDrawer", async () => {
            Hide("Areas/ClosedDrawer");
            _player.Play("openDrawer");
            AudioEngine.PlaySound(AudioEngine.Sound.DrawerOpen);
            if (State["roomEastDeskKnifeTaken"] == "false") {
                await ToSignal(_player, AnimationPlayer.SignalName.AnimationFinished);
                //GetTree().CreateTimer(_player.CurrentAnimationLength).Timeout +=
                    //() => Show("Areas/Knife");
                Show("Areas/Knife");
            }
        });

        OnEmptyUse("Areas/OpenDrawer", () => {
            Hide("Areas/OpenDrawer");
            Hide("Areas/Knife");
            _player.Play("closeDrawer");
            AudioEngine.PlaySound(AudioEngine.Sound.DrawerOpen);
        });

        Hide("Areas/OpenDrawer");
        _player.AnimationFinished += (StringName name) => {
            if (name == "openDrawer") Show("Areas/OpenDrawer");
            else if (name == "closeDrawer") Show("Areas/ClosedDrawer");
        };

        if (State["roomEastDeskKeyTaken"] == "true")
        {
            Hide("Areas/Key");
            Hide("Sprites/Key");
        }

        if (State["roomEastDeskBulbTaken"] == "true")
        {
            Hide("Areas/Bulb");
            Hide("Sprites/Bulb");
        }

        if (State["roomEastDeskKnifeTaken"] == "true")
        {
            Hide("Areas/Knife");
            Hide("Sprites/Drawer/Knife");
        }
    }
}
