using Godot;
using System;
using System.Text;

public partial class RoomEastSafe : RoomBase
{
    private AnimationPlayer _handlePlayer;
    private AnimationPlayer _crystalPlayer;

    public override void _Ready()
    {
        _handlePlayer = GetNode<AnimationPlayer>("HandleAnimationPlayer");
        _crystalPlayer = GetNode<AnimationPlayer>("CrystalAnimationPlayer");
        _crystalPlayer.Play("crystalHover");

        ConnectRoomChange("Areas/MoveDown", "RoomEast", AudioEngine.Sound.None);
    }

    protected override void SetDefaults()
    {
    }

    protected override void InitState()
    {
        OnEmptyUse("Areas/Buttons/IncDigit1", () => incSafeDigit(1));
        OnEmptyUse("Areas/Buttons/IncDigit2", () => incSafeDigit(2));
        OnEmptyUse("Areas/Buttons/IncDigit3", () => incSafeDigit(3));
        OnEmptyUse("Areas/Buttons/IncDigit4", () => incSafeDigit(4));
        OnEmptyUse("Areas/Buttons/DecDigit1", () => decSafeDigit(1));
        OnEmptyUse("Areas/Buttons/DecDigit2", () => decSafeDigit(2));
        OnEmptyUse("Areas/Buttons/DecDigit3", () => decSafeDigit(3));
        OnEmptyUse("Areas/Buttons/DecDigit4", () => decSafeDigit(4));

        OnEmptyUse("Areas/Handle", () => {
            if (State["roomEastSafeCode"] == State["roomEastCorrectSafeCode"])
            {
                State["roomEastSafeOpen"] = "true";
                openSafe();
            }
            else
            {
                _handlePlayer.Play("wrongCode");
                AudioEngine.PlaySound(AudioEngine.Sound.SafeLatched);
            }
        });

        OnEmptyUse("Areas/Crystal", () => {
            Inventory.AddItem(Item.Id.Crystal);
            State["roomEastSafeCrystalTaken"] = "true";
            Hide("Areas/Crystal");
            Hide("Sprites/Crystal");
        });

        if (State["roomEastBannerBarTaken"] == "true")
        {
            Hide("Sprites/BannerBar");
        }

        if (State["roomEastSafeOpen"] == "true")
        {
            Hide("Areas/Buttons");
            Hide("Areas/Handle");
            Hide("Sprites/DoorClosed");
            Hide("Sprites/Handle");
            Hide("Sprites/Digits");
        }
        else
        {
            Hide("Areas/Crystal");
            Hide("Sprites/DoorOpen");
        }

        if (State["roomEastSafeCrystalTaken"] == "true")
        {
            Hide("Areas/Crystal");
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

    private void incSafeDigit(int digit)
    {
        var sb = new StringBuilder(State["roomEastSafeCode"], 4);
        int value = sb[digit - 1] - 0x30;
        value = (value + 1) % 10;
        GetNode<AnimatedSprite2D>($"Sprites/Digits/Digit{digit}").SetFrame(value);
        AudioEngine.PlaySound(AudioEngine.Sound.Beep);
        sb[digit - 1] = (char)(value + 0x30);
        State["roomEastSafeCode"] = sb.ToString();
    }

    private void decSafeDigit(int digit)
    {
        var sb = new StringBuilder(State["roomEastSafeCode"], 4);
        int value = sb[digit - 1] - 0x30;
        value = (value + 9) % 10;
        GetNode<AnimatedSprite2D>($"Sprites/Digits/Digit{digit}").SetFrame(value);
        AudioEngine.PlaySound(AudioEngine.Sound.Beep);
        sb[digit - 1] = (char)(value + 0x30);
        State["roomEastSafeCode"] = sb.ToString();
    }

    private async void openSafe()
    {
        Hide("Areas/Buttons");
        Hide("Areas/Handle");
        _handlePlayer.Play("rotateHandle");
        AudioEngine.PlaySound(AudioEngine.Sound.SafeUnlatch);
        await ToSignal(_handlePlayer, AnimationPlayer.SignalName.AnimationFinished);
        AudioEngine.PlaySound(AudioEngine.Sound.SafeOpen);
        await Sleep(.5);
        Hide("Sprites/DoorClosed");
        Hide("Sprites/Handle");
        Hide("Sprites/Digits");
        Show("Areas/Crystal");
        Show("Sprites/DoorOpen");
    }
}
