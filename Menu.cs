using Godot;
using System;

public partial class Menu : Node2D
{
    [Signal]
    public delegate void StartGameEventHandler();

    private AudioEngine _audioEngine;
    private AnimationPlayer _player;
    private Label _titleLabel;
    private Label _newGameLabel;
    private Label _creditsLabel;
    private Label _quitLabel;
    private Label _backLabel;

    public override void _Ready()
    {
        _player = GetNode<AnimationPlayer>("AnimationPlayer");
        _titleLabel = GetNode<Label>("Title");
        _newGameLabel = GetNode<Label>("NewGame");
        _creditsLabel = GetNode<Label>("Credits");
        _quitLabel = GetNode<Label>("Quit");
        _backLabel = GetNode<Label>("Back");

        _newGameLabel.MouseEntered += () => onMouseEnter(_newGameLabel);
        _newGameLabel.MouseExited += () => onMouseExit(_newGameLabel);
        _newGameLabel.GuiInput += onNewGameClick;

        _creditsLabel.MouseEntered += () => onMouseEnter(_creditsLabel);
        _creditsLabel.MouseExited += () => onMouseExit(_creditsLabel);
        _creditsLabel.GuiInput += onCreditsClick;

        _quitLabel.MouseEntered += () => onMouseEnter(_quitLabel);
        _quitLabel.MouseExited += () => onMouseExit(_quitLabel);
        _quitLabel.GuiInput += onQuitClick;

        _backLabel.MouseEntered += () => onMouseEnter(_backLabel);
        _backLabel.MouseExited += () => onMouseExit(_backLabel);
        _backLabel.GuiInput += onBackClick;
    }

    public void Initialize(AudioEngine audioEngine)
    {
        _audioEngine = audioEngine;
    }

    private void onMouseEnter(Label label)
    {
        _audioEngine.PlaySound(AudioEngine.Sound.Hover);
        label.AddThemeColorOverride("font_color", new Color("#ffffff"));
    }

    private void onMouseExit(Label label)
    {
        label.AddThemeColorOverride("font_color", new Color("#b0b0b0"));
    }

    private void onNewGameClick(InputEvent e)
    {
        if (e is InputEventMouseButton clickEvent)
        {
            if (clickEvent.Pressed)
            {
                EmitSignal(SignalName.StartGame);
            }
        }
    }

    private void onCreditsClick(InputEvent e)
    {
        if (e is InputEventMouseButton clickEvent)
        {
            if (clickEvent.Pressed)
            {
                playCredits();
            }
        }
    }

    private void onQuitClick(InputEvent e)
    {
        if (e is InputEventMouseButton clickEvent)
        {
            if (clickEvent.Pressed)
            {
                GetTree().Quit();
            }
        }
    }

    private void onBackClick(InputEvent e)
    {
        if (e is InputEventMouseButton clickEvent)
        {
            if (clickEvent.Pressed)
            {
                exitCredits();
            }
        }
    }

    private async void playCredits()
    {
        _titleLabel.Visible = false;
        _newGameLabel.Visible = false;
        _creditsLabel.Visible = false;
        _quitLabel.Visible = false;
        _backLabel.Visible = true;
        _player.Play("scrollUp");
        await ToSignal(_player, AnimationPlayer.SignalName.AnimationFinished);
        exitCredits();
    }

    private void exitCredits()
    {
        _titleLabel.Visible = true;
        _newGameLabel.Visible = true;
        _creditsLabel.Visible = true;
        _quitLabel.Visible = true;
        _backLabel.Visible = false;
        _player.Play("RESET");
    }

}
