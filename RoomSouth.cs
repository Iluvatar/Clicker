using Godot;
using System;

public partial class RoomSouth : RoomBase
{
    public override void _Ready()
    {
        ConnectRoomChange("Areas/MoveLeft", "RoomEast");
        ConnectRoomChange("Areas/MoveRight", "RoomWest");
        ConnectRoomChange("Areas/MoveDown", "RoomFloor");

        GetNode<AnimatedSprite2D>("Sprites/TvStatic").Play("static");
    }

    protected override void SetDefaults()
    {
        State.Ensure("roomWestLeverPulled", "false");
        State.Ensure("roomSouthLadder1Fixed", "false");
        State.Ensure("roomSouthLadder2Fixed", "false");
        State.Ensure("roomSouthLadderFixed", "false");
        State.Ensure("roomSouthTvOn", "false");
        State.Ensure("roomSouthTvFixed", "false");
    }

    protected override void InitState()
    {
        OnEmptyUse("Areas/TV", () => {
            if (State["roomSouthTvOn"] == "false")
            {
                turnTvOn();
            }
            else
            {
                turnTvOff();
            }
        });

        OnEmptyUse("Areas/Ladder", () => {
            if (State["roomSouthLadderFixed"] == "false")
            {
                ShowMessage("The rungs are missing");
            }
        });

        OnItemUse(Item.Id.BannerBar, "Areas/Ladder", () => {
            State["roomSouthLadder1Fixed"] = "true";
            Inventory.ConsumeActiveItem();
            Show("Sprites/LadderRung1");
            AudioEngine.PlaySound(AudioEngine.Sound.WoodHit);
            if (State["roomSouthLadder2Fixed"] == "true")
            {
                State["roomSouthLadderFixed"] = "true";
                ConnectRoomChange("Areas/Ladder", "RoomAttic", AudioEngine.Sound.LadderClimb);
            }
        });

        OnItemUse(Item.Id.Poker, "Areas/Ladder", () => {
            State["roomSouthLadder2Fixed"] = "true";
            Inventory.ConsumeActiveItem();
            Show("Sprites/LadderRung2");
            AudioEngine.PlaySound(AudioEngine.Sound.WoodHit);
            if (State["roomSouthLadder1Fixed"] == "true")
            {
                State["roomSouthLadderFixed"] = "true";
                ConnectRoomChange("Areas/Ladder", "RoomAttic", AudioEngine.Sound.LadderClimb);
            }
        });

        OnItemUse(Item.Id.Wires, "Areas/TV", () => {
            State["roomSouthTvFixed"] = "true";
            Inventory.ConsumeActiveItem();
            Show("Sprites/TvAntenna");
            AudioEngine.PlaySound(AudioEngine.Sound.AntennaPlace);
            if (State["roomSouthTvOn"] == "true")
            {
                Hide("Sprites/TvStatic");
                AudioEngine.StopSound(AudioEngine.Sound.TvStatic);
            }
        });

        if (State["roomWestLeverPulled"] != "true")
        {
            Hide("Areas/Ladder");
            Hide("Sprites/Ladder");
        }

        if (State["roomSouthLadder1Fixed"] == "false")
        {
            Hide("Sprites/LadderRung1");
        }

        if (State["roomSouthLadder2Fixed"] == "false")
        {
            Hide("Sprites/LadderRung2");
        }

        if (State["roomSouthLadder1Fixed"] == "true" &&
            State["roomSouthLadder2Fixed"] == "true")
        {
            ConnectRoomChange("Areas/Ladder", "RoomAttic", AudioEngine.Sound.LadderClimb);
        }

        if (State["roomSouthTvOn"] == "true")
        {
            turnTvOff();
            turnTvOn();
        }
        else
        {
            turnTvOff();
        }

        if (State["roomSouthTvFixed"] == "false")
        {
            Hide("Sprites/TvAntenna");
        }

        setTvCode();
        GetNode<AnimationPlayer>("AnimationPlayer").Play("moveDigits");
    }

    private void setTvCode()
    {
        int codeDigit3 = State["roomEastCorrectSafeCode"][2] - 0x30;
        int codeDigit4 = State["roomEastCorrectSafeCode"][3] - 0x30;
        GetNode<AnimatedSprite2D>("Sprites/TvDigit1").SetFrame(codeDigit3);
        GetNode<AnimatedSprite2D>("Sprites/TvDigit2").SetFrame(codeDigit4);
    }

    private void turnTvOn()
    {
        State["roomSouthTvOn"] = "true";
        Hide("Sprites/TvOff");
        if (State["roomSouthTvFixed"] == "true")
        {
            Hide("Sprites/TvStatic");
        }
        else
        {
            GetNode<AnimatedSprite2D>("Sprites/TvStatic").Play("static");
            AudioEngine.PlaySound(AudioEngine.Sound.TvStatic, 0, true, true);
        }
    }

    private void turnTvOff()
    {
        State["roomSouthTvOn"] = "false";
        Show("Sprites/TvOff");
        AudioEngine.StopSound(AudioEngine.Sound.TvStatic);
    }
}
