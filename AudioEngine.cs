using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class AudioEngine : Node2D
{
    public enum Sound
    {
        None,
        GainItem,
        LadderThud,
        FireCrackle,
        WaterPour,
        PaperTear,
        DrawerOpen,
        DoorLocked,
        TvStatic,
        WoodHit,
        BoxOpen,
        ClothPlace,
        BulbSqueak,
        AntennaPlace,
        Beep,
        LadderClimb,
        SafeLatched,
        SafeUnlatch,
        SafeOpen,
        RoomChange,
        Background1,
        ElevatorMove,
        Ding,
        DoorOpen,
        DoorOpen2,
        PowerOn,
        FireStart,
        DoorScrape,
        FrameDrop,
        Birdsong,
        Transition,
        Hover,
        BrickUnlock,
        MenuBackground,
    }

    private Dictionary<Sound, AudioStreamPlayer> _idToPlayer;
    private List<AudioStreamPlayer> _sceneSounds = new();

    public override void _Ready()
    {
        _idToPlayer = new()
        {
            { Sound.GainItem, GetNode<AudioStreamPlayer>("GainItem") },
            { Sound.LadderThud, GetNode<AudioStreamPlayer>("LadderThud") },
            { Sound.FireCrackle, GetNode<AudioStreamPlayer>("FireCrackle") },
            { Sound.WaterPour, GetNode<AudioStreamPlayer>("WaterPour") },
            { Sound.PaperTear, GetNode<AudioStreamPlayer>("PaperTear") },
            { Sound.DrawerOpen, GetNode<AudioStreamPlayer>("DrawerOpen") },
            { Sound.DoorLocked, GetNode<AudioStreamPlayer>("DoorLocked") },
            { Sound.TvStatic, GetNode<AudioStreamPlayer>("TvStatic") },
            { Sound.WoodHit, GetNode<AudioStreamPlayer>("WoodHit") },
            { Sound.BoxOpen, GetNode<AudioStreamPlayer>("BoxOpen") },
            { Sound.ClothPlace, GetNode<AudioStreamPlayer>("ClothPlace") },
            { Sound.BulbSqueak, GetNode<AudioStreamPlayer>("BulbSqueak") },
            { Sound.AntennaPlace, GetNode<AudioStreamPlayer>("AntennaPlace") },
            { Sound.Beep, GetNode<AudioStreamPlayer>("Beep") },
            { Sound.LadderClimb, GetNode<AudioStreamPlayer>("LadderClimb") },
            { Sound.SafeLatched, GetNode<AudioStreamPlayer>("SafeLatched") },
            { Sound.SafeUnlatch, GetNode<AudioStreamPlayer>("SafeUnlatch") },
            { Sound.SafeOpen, GetNode<AudioStreamPlayer>("SafeOpen") },
            { Sound.RoomChange, GetNode<AudioStreamPlayer>("RoomChange") },
            { Sound.Background1, GetNode<AudioStreamPlayer>("Background1") },
            { Sound.ElevatorMove, GetNode<AudioStreamPlayer>("ElevatorMove") },
            { Sound.Ding, GetNode<AudioStreamPlayer>("Ding") },
            { Sound.DoorOpen, GetNode<AudioStreamPlayer>("DoorOpen") },
            { Sound.DoorOpen2, GetNode<AudioStreamPlayer>("DoorOpen2") },
            { Sound.PowerOn, GetNode<AudioStreamPlayer>("PowerOn") },
            { Sound.FireStart, GetNode<AudioStreamPlayer>("FireStart") },
            { Sound.DoorScrape, GetNode<AudioStreamPlayer>("DoorScrape") },
            { Sound.FrameDrop, GetNode<AudioStreamPlayer>("FrameDrop") },
            { Sound.Birdsong, GetNode<AudioStreamPlayer>("Birdsong") },
            { Sound.Transition, GetNode<AudioStreamPlayer>("Transition") },
            { Sound.Hover, GetNode<AudioStreamPlayer>("Hover") },
            { Sound.BrickUnlock, GetNode<AudioStreamPlayer>("BrickUnlock") },
            { Sound.MenuBackground, GetNode<AudioStreamPlayer>("MenuBackground") },
        };
    }

    public void OnRoomChange()
    {
        foreach (var player in _sceneSounds)
        {
            player.Stop();
        }
        _sceneSounds.Clear();
    }

    public async Task PlaySound(Sound sound, double delay=0, bool loop=false, bool roomLocal=false)
    {
        if (delay > 0)
        {
            await ToSignal(GetTree().CreateTimer(delay), SceneTreeTimer.SignalName.Timeout);
        }
        var player = _idToPlayer[sound];
        if (roomLocal)
        {
            _sceneSounds.Add(player);
        }
        if (loop)
        {
            ((AudioStreamMP3)player.Stream).Loop = true;
        }
        player.Play();
        await ToSignal(player, AudioStreamPlayer.SignalName.Finished);
    }

    public void StopSound(Sound sound)
    {
        var player = _idToPlayer[sound];
        player.Stop();
    }
}
