using Godot;
using System;

public partial class RoomEast : RoomBase
{
    private AnimationPlayer _player;

    public override void _Ready()
    {
        _player = GetNode<AnimationPlayer>("AnimationPlayer");
        _player.Play("crystalHover");

        ConnectRoomChange("Areas/MoveLeft", "RoomNorth");
        ConnectRoomChange("Areas/MoveRight", "RoomSouth");
        ConnectRoomChange("Areas/MoveDown", "RoomFloor");
        ConnectRoomChange("Areas/Desk", "RoomEastDesk", AudioEngine.Sound.None);
        ConnectRoomChange("Areas/Safe", "RoomEastSafe", AudioEngine.Sound.None);

        GetNode<AnimatedSprite2D>("Sprites/Digits/Digit1").SetFrame(1);
        GetNode<AnimatedSprite2D>("Sprites/Digits/Digit2").SetFrame(2);
        GetNode<AnimatedSprite2D>("Sprites/Digits/Digit3").SetFrame(3);
        GetNode<AnimatedSprite2D>("Sprites/Digits/Digit4").SetFrame(4);
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomEastBannerTaken", "false");
        State.Ensure("roomEastBannerBarTaken", "false");
        State.Ensure("roomEastDeskBulbTaken", "false");
        State.Ensure("roomEastDeskKeyTaken", "false");
        State.Ensure("roomEastSafeCode", "0000");
        State.Ensure("roomEastSafeOpen", "false");
        State.Ensure("roomEastSafeCrystalTaken", "false");
    }

    protected override void InitState()
    {
        OnEmptyUse("Areas/Banner", () => {
            Inventory.AddItem(Item.Id.Banner);
            State["roomEastBannerTaken"] = "true";
            Hide("Areas/Banner");
            Hide("Sprites/Banner");
            Show("Areas/BannerBar");
            Show("Areas/Safe");
        });

        OnEmptyUse("Areas/BannerBar", () => {
            Inventory.AddItem(Item.Id.BannerBar);
            State["roomEastBannerBarTaken"] = "true";
            Hide("Areas/BannerBar");
            Hide("Sprites/BannerBar");
        });

        if (State["roomEastBannerTaken"] == "true")
        {
            Hide("Areas/Banner");
            Hide("Sprites/Banner");
        }
        else
        {
            Hide("Areas/BannerBar");
            Hide("Areas/Safe");
        }

        if (State["roomEastBannerBarTaken"] == "true")
        {
            Hide("Areas/BannerBar");
            Hide("Sprites/BannerBar");
        }

        if (State["roomEastDeskBulbTaken"] == "true")
        {
            Hide("Sprites/Bulb");
        }

        if (State["roomEastDeskKeyTaken"] == "true")
        {
            Hide("Sprites/Key");
        }

        if (State["roomEastSafeOpen"] == "true")
        {
            Hide("Sprites/SafeClosed");
            Hide("Sprites/Digits");
        }
        else
        {
            Hide("Sprites/SafeOpen");
        }

        if (State["roomEastSafeCrystalTaken"] == "true")
        {
            Hide("Sprites/Crystal");
        }

        setSafeDigit(1);
        setSafeDigit(2);
        setSafeDigit(3);
        setSafeDigit(4);
    }

    private void setSafeDigit(int digit)
    {
        int value = State["roomEastSafeCode"][digit - 1] - 0x30;
        GetNode<AnimatedSprite2D>($"Sprites/Digits/Digit{digit}").SetFrame(value);
    }
}
