using Godot;
using System;
using System.Collections.Generic;

public partial class Item : Node2D
{
    public enum Id
    {
        None,
        Banner,
        BannerBar,
        Bulb,
        Key1,
        Knife,
        Wires,
        Poker,
        WaterJug,
        Matches,
        Key2,
        Crystal,
    }

    private static Dictionary<Id,(String, Vector2)> itemInfo = new()
    {
        { Id.Banner, ("Green banner", new Vector2(0, 0)) },
        { Id.BannerBar, ("Wooden stick", new Vector2(1, 0)) },
        { Id.Bulb, ("UV bulb", new Vector2(2, 0)) },
        { Id.Key1, ("Gold key", new Vector2(3, 0)) },
        { Id.Knife, ("Knife", new Vector2(4, 0)) },
        { Id.Wires, ("Loose wires", new Vector2(0, 1)) },
        { Id.Poker, ("Fire poker", new Vector2(1, 1)) },
        { Id.WaterJug, ("Jug of water", new Vector2(2, 1)) },
        { Id.Matches, ("Matches", new Vector2(3, 1)) },
        { Id.Key2, ("Rust red key", new Vector2(4, 1)) },
        { Id.Crystal, ("Energy crystal", new Vector2(0, 2)) },
    };

    public Id ItemId;
    public String DisplayName;
    public Vector2 BasePosition;
    public bool IsActive = false;
    public int LabelOffset = 50;

    private Label _label;
    private Sprite2D _sprite;
    private ClickableArea _hitbox;

    public override void _Ready()
    {
        _label = GetNode<Label>("Label");
        _sprite = GetNode<Sprite2D>("Sprite");
        _hitbox = GetNode<ClickableArea>("Hitbox");
    }

    public void Initialize(Id itemId)
    {
        var (displayName, coords) = itemInfo[itemId];
        ItemId = itemId;
        DisplayName = displayName;

        var texture = (AtlasTexture)GetNode<Sprite2D>("Sprite").Texture;
        int scale = 80;
        var topLeft = new Vector2(coords.X * scale, coords.Y * 80);
        texture.Region = new Rect2(topLeft, new Vector2(scale, scale));

        _label.Text = DisplayName;
        _label.Size = _label.GetMinimumSize();
        _label.Position = new Vector2(-_label.Size.X / 2, LabelOffset);
        _label.Visible = false;
        _hitbox.MouseEntered += () => _label.Visible = true;
        _hitbox.MouseExited += () => _label.Visible = false;
    }

    public override void _Process(double delta)
    {
        Position = BasePosition;
        if (IsActive)
        {
            var mousePos = GetViewport().GetMousePosition();
            _sprite.GlobalPosition = mousePos;
            _sprite.ZIndex = 10;
            _label.Visible = false;
        }
        else
        {
            _sprite.Position = new Vector2(0, 0);
            _sprite.ZIndex = 0;
        }
    }
}
