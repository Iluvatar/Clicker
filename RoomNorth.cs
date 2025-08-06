using Godot;
using System;

public partial class RoomNorth : RoomBase
{
    private AnimationPlayer _player;
    private ScreenShake _screenShake;

    public override void _Ready()
    {
        _player = GetNode<AnimationPlayer>("AnimationPlayer");
        _screenShake = GetNode<ScreenShake>("ScreenShake");
        _screenShake.Initialize(this);

        ConnectRoomChange("Areas/MoveLeft", "RoomWest");
        ConnectRoomChange("Areas/MoveRight", "RoomEast");
        ConnectRoomChange("Areas/MoveDown", "RoomFloor");
        ConnectRoomChange("Areas/DoorWindow", "RoomOutside");
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomNorthStitchOpened", "false");
        State.Ensure("roomNorthWiresTaken", "false");
        State.Ensure("roomNorthCrystalEntered", "false");
        State.Ensure("roomNorthDoorOpen", "false");
    }

    protected override void InitState()
    {
        OnEmptyUse("Areas/Door", async () => {
            if (State["roomNorthCrystalEntered"] == "false")
            {
                ShowMessage("It won't open");
                AudioEngine.PlaySound(AudioEngine.Sound.DoorLocked);
            }
            else
            {
                State["roomNorthDoorOpen"] = "true";
                Hide("Areas/Door");
                Hide("Sprites/DoorClosed");
                Show("Areas/Lock");
                Show("Sprites/DoorOpen");
                AudioEngine.PlaySound(AudioEngine.Sound.DoorOpen2);
            }
        });

        OnEmptyUse("Areas/Stitch", () => {
            if (State["roomNorthStitchOpened"] == "true")
            {
                Inventory.AddItem(Item.Id.Wires);
                State["roomNorthWiresTaken"] = "true";
                Hide("Areas/Stitch");
                Hide("Sprites/Wires");
            }
        });

        OnItemUse(Item.Id.Knife, "Areas/Stitch", () => {
            State["roomNorthStitchOpened"] = "true";
            Inventory.ConsumeActiveItem();
            Show("Sprites/WallBack");
            Show("Sprites/Wires");
            Show("Sprites/StitchOpen");
            AudioEngine.PlaySound(AudioEngine.Sound.PaperTear);
        });

        OnItemUse(Item.Id.Crystal, "Areas/ControlPanel", () => {
            State["roomNorthCrystalEntered"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/ControlPanel");
            Hide("Areas/DoorWindow");
            Show("Sprites/Crystal");
            EmitSignal(SignalName.StartFinalScene);
            doElevatorRide();
        });

        OnItemUse(Item.Id.Key2, "Areas/Lock", () => {
            Inventory.ConsumeActiveItem();
            playOutro();
        });

        if (State["roomNorthStitchOpened"] == "false")
        {
            Hide("Sprites/WallBack");
            Hide("Sprites/Wires");
            Hide("Sprites/StitchOpen");
        }

        if (State["roomNorthWiresTaken"] == "true")
        {
            Hide("Areas/Stitch");
            Hide("Sprites/Wires");
        }

        if (State["roomNorthCrystalEntered"] == "false")
        {
            Hide("Sprites/BackgroundFinal");
            Hide("Sprites/BrickWallLeft");
            Hide("Sprites/BrickWallRight");
            Hide("Sprites/Crystal");
            Hide("Sprites/StatusOn");
        }
        else
        {
            Hide("Areas/DoorWindow");
            Hide("Areas/ControlPanel");
            Hide("Sprites/BackgroundMoving");
            Hide("Sprites/BackgroundFinal");
            Hide("Sprites/StatusOff");
        }

        if (State["roomNorthDoorOpen"] == "false")
        {
            Hide("Areas/Lock");
            Hide("Sprites/DoorOpen");
        }
        else
        {
            Hide("Areas/Door");
            Hide("Sprites/DoorClosed");
            Show("Sprites/DoorOpen");
        }
    }

    private async void doElevatorRide()
    {
        Hide("Areas");
        AudioEngine.PlaySound(AudioEngine.Sound.PowerOn);
        await Sleep(2.3);
        AudioEngine.PlaySound(AudioEngine.Sound.ElevatorMove);
        await Sleep(.5);
        _screenShake.SetTarget(6, 5);
        for (var i = 0; i < 3; i++)
        {
            _player.Play("moveUpLoop");
            await ToSignal(_player, AnimationPlayer.SignalName.AnimationFinished);
        }
        Hide("Sprites/BackgroundMoving");
        Show("Sprites/BackgroundFinal");
        _player.Play("moveUp");
        _screenShake.SetTarget(2, .5f);
        await ToSignal(_player, AnimationPlayer.SignalName.AnimationFinished);
        AudioEngine.PlaySound(AudioEngine.Sound.Ding);
        Hide("Sprites/StatusOff");
        Hide("Sprites/BackgroundFinal");
        Show("Areas");
        Show("Sprites/StatusOn");
        Show("Sprites/BrickWallLeft");
        Show("Sprites/BrickWallRight");
        _screenShake.Reset();
    }

    private async void playOutro()
    {
        Hide("Areas");
        AudioEngine.PlaySound(AudioEngine.Sound.BrickUnlock);
        await Sleep(1.75);
        _player.Play("openWall");
        AudioEngine.PlaySound(AudioEngine.Sound.DoorScrape);
        await ToSignal(_player, AnimationPlayer.SignalName.AnimationFinished);
        var birdsDone = AudioEngine.PlaySound(AudioEngine.Sound.Birdsong);
        await Sleep(4);
        _player.Play("dropFrame");
        AudioEngine.PlaySound(AudioEngine.Sound.FrameDrop);
        await birdsDone;
        EmitSignal(SignalName.EndGame);
    }
}
