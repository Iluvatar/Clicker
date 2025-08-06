using Godot;
using System;

public partial class RoomAttic : RoomBase
{
    public override void _Ready()
    {
        ConnectRoomChange("Areas/MoveDown", "RoomSouth", AudioEngine.Sound.LadderClimb);
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomAtticWindowCovered", "false");
        State.Ensure("roomAtticBoxOpened", "false");
        State.Ensure("roomAtticMatchesTaken", "false");
        State.Ensure("roomAtticLampFixed", "false");
    }

    protected override void InitState()
    {
        OnEmptyText("Areas/Box", "It's locked");

        OnEmptyUse("Areas/Matches", () => {
            Inventory.AddItem(Item.Id.Matches);
            State["roomAtticMatchesTaken"] = "true";
            Hide("Areas/Matches");
            Hide("Sprites/Matches");
        });

        OnItemUse(Item.Id.Banner, "Areas/Window", () => {
            State["roomAtticWindowCovered"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/Window");
            Hide("Sprites/LightBeam");
            Hide("Sprites/LightBeamFloor");
            Show("Sprites/Curtain");
            Show("Sprites/Dark");
            AudioEngine.PlaySound(AudioEngine.Sound.ClothPlace);
            if (State["roomAtticLampFixed"] == "true")
            {
                Show("Sprites/UvGlow");
                Show("Sprites/Digit1");
                Show("Sprites/Digit2");
                Show("Sprites/Splat");
            }
        });

        OnItemUse(Item.Id.Key1, "Areas/Box", () => {
            State["roomAtticBoxOpened"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/Box");
            Hide("Sprites/BoxClosed");
            Show("Areas/Matches");
            Show("Sprites/Matches");
            Show("Sprites/BoxOpen");
            AudioEngine.PlaySound(AudioEngine.Sound.BoxOpen);
        });

        OnItemUse(Item.Id.Bulb, "Areas/Lamp", () => {
            State["roomAtticLampFixed"] = "true";
            Inventory.ConsumeActiveItem();
            Hide("Areas/Lamp");
            Show("Sprites/Bulb");
            AudioEngine.PlaySound(AudioEngine.Sound.BulbSqueak);
            if (State["roomAtticWindowCovered"] == "true")
            {
                Show("Sprites/UvGlow");
                Show("Sprites/Digit1");
                Show("Sprites/Digit2");
                Show("Sprites/Splat");
            }
        });

        if (State["roomAtticWindowCovered"] == "false")
        {
            Hide("Sprites/Curtain");
            Hide("Sprites/Dark");
        }
        else
        {
            Hide("Areas/Window");
            Hide("Sprites/LightBeam");
            Hide("Sprites/LightBeamFloor");
        }

        if (State["roomAtticWindowCovered"] == "false" || State["roomAtticLampFixed"] == "false")
        {
            Hide("Sprites/UvGlow");
            Hide("Sprites/Digit1");
            Hide("Sprites/Digit2");
            Hide("Sprites/Splat");
        }

        if (State["roomAtticBoxOpened"] == "false")
        {
            Hide("Areas/Matches");
            Hide("Sprites/Matches");
            Hide("Sprites/BoxOpen");
        }
        else
        {
            Hide("Areas/Box");
            Hide("Sprites/BoxClosed");
        }

        if (State["roomAtticBoxOpened"] == "false" ||
            State["roomAtticMatchesTaken"] == "true")
        {
            Hide("Areas/Matches");
            Hide("Sprites/Matches");
        }

        if (State["roomAtticLampFixed"] == "true")
        {
            Hide("Areas/Lamp");
        }
        else
        {
            Hide("Sprites/Bulb");
        }

        setWallCode();
    }

    private void setWallCode()
    {
        int codeDigit1 = State["roomEastCorrectSafeCode"][0] - 0x30;
        int codeDigit2 = State["roomEastCorrectSafeCode"][1] - 0x30;
        GetNode<AnimatedSprite2D>("Sprites/Digit1").SetFrame(codeDigit1);
        GetNode<AnimatedSprite2D>("Sprites/Digit2").SetFrame(codeDigit2);
    }
}
