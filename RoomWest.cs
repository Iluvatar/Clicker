using Godot;
using System;
using System.Collections.Generic;

public partial class RoomWest : RoomBase
{
    public override void _Ready()
    {
        ConnectRoomChange("Areas/MoveLeft", "RoomSouth");
        ConnectRoomChange("Areas/MoveRight", "RoomNorth");
        ConnectRoomChange("Areas/MoveDown", "RoomFloor");
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomWestLeverPulled", "false");
        State.Ensure("roomWestPokerTaken", "false");
        State.Ensure("roomWestFireLit", "false");
        State.Ensure("roomWestJugMelted", "false");
        State.Ensure("roomWestJugTaken", "false");
    }

    protected override void InitState()
    {
        OnEmptyUse("Areas/LeverArm", () => {
            State["roomWestLeverPulled"] = "true";
            Hide("Areas/LeverArm");
            Hide("Sprites/LeverArmUp");
            Show("Sprites/LeverArmDown");
            AudioEngine.PlaySound(AudioEngine.Sound.LadderThud);
        });

        OnEmptyUse("Areas/Poker", () => {
            Inventory.AddItem(Item.Id.Poker);
            State["roomWestPokerTaken"] = "true";
            Hide("Areas/Poker");
            Hide("Sprites/Poker");
        });

        OnEmptyUse("Areas/Jug", () => {
            if (State["roomWestJugMelted"] == "true") {
                Inventory.AddItem(Item.Id.WaterJug);
                State["roomWestJugTaken"] = "true";
                Hide("Areas/Jug");
                Hide("Sprites/JugMelted");
            }
            else
            {
                ShowMessage("It's frozen to the mantel...");
            }
        });

        OnItemUse(Item.Id.Matches, "Areas/Logs", () => {
            State["roomWestFireLit"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/Logs");
            Hide("Sprites/FireShadow");
            Hide("Sprites/FireShadowBack");
            Show("Sprites/Fire");
            Show("Sprites/FireLight");
            AudioEngine.PlaySound(AudioEngine.Sound.FireStart);
            startFire();
            meltWater();
        });

        if (State["roomWestLeverPulled"] == "false")
        {
            Hide("Sprites/LeverArmDown");
        }
        else
        {
            Hide("Areas/LeverArm");
            Hide("Sprites/LeverArmUp");
        }

        if (State["roomWestPokerTaken"] == "true")
        {
            Hide("Areas/Poker");
            Hide("Sprites/Poker");
        }

        if (State["roomWestFireLit"] == "true")
        {
            State["roomWestJugMelted"] = "true";
            Hide("Sprites/FireShadow");
            Hide("Sprites/FireShadowBack");
            Hide("Sprites/JugFrozen");
            startFire();
        }
        else
        {
            Hide("Sprites/Fire");
            Hide("Sprites/FireLight");
        }

        if (State["roomWestJugTaken"] == "true")
        {
            Hide("Areas/Jug");
            Hide("Sprites/JugMelted");
        }
    }

    private void startFire()
    {
        GetNode<AnimatedSprite2D>("Sprites/Fire").Play("blaze");
        AudioEngine.PlaySound(AudioEngine.Sound.FireCrackle, 0, true, true);
    }

    private void meltWater()
    {
        var tween = GetTree().CreateTween();
        tween.SetEase(Tween.EaseType.In);
        tween.SetTrans(Tween.TransitionType.Cubic);
        tween.TweenProperty(GetNode("Sprites/JugFrozen"), "self_modulate", new Color(0, 0, 0, 0), 4f);
        tween.TweenCallback(Callable.From(() => State["roomWestJugMelted"] = "true"));
    }
}
