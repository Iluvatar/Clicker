using Godot;
using System;

public partial class RoomOutside : RoomBase
{
    public override void _Ready()
    {
        ConnectRoomChange("Areas/MoveBack", "RoomNorth", AudioEngine.Sound.None);
    }
}
