using Godot;
using System;

public partial class ClickableArea : Node2D
{
    [Signal]
    public delegate void ClickedEventHandler();

    [Signal]
    public delegate void MouseEnteredEventHandler();

    [Signal]
    public delegate void MouseExitedEventHandler();

    public static ClickableArea Make(Vector2 size, Vector2 center)
    {
        var areaScene = GD.Load<PackedScene>("res://ClickableArea.tscn");
        var area = areaScene.Instantiate<ClickableArea>();
        var shape = area.GetNode<CollisionShape2D>("Area/Shape");
        ((RectangleShape2D)shape.Shape).Size = size;
        shape.Position = center;
        return area;
    }

    public override void _Ready()
    {
        var area = GetNode<Area2D>("Area");
        area.MouseEntered += OnMouseEnter;
        area.MouseExited+= OnMouseExit;
        area.InputEvent += OnInputEvent;
        area.MouseEntered += () => EmitSignal(SignalName.MouseEntered);
        area.MouseExited += () => EmitSignal(SignalName.MouseExited);
    }

    private void OnMouseEnter()
    {
        Input.SetDefaultCursorShape(Input.CursorShape.PointingHand);
    }

    private void OnMouseExit()
    {
        Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
    }

    private void OnInputEvent(Node viewport, InputEvent e, long shapeIdx)
    {
        if (e is InputEventMouseButton eventButton)
        {
            if (eventButton.Pressed)
            {
                EmitSignal(SignalName.Clicked);
            }
        }
    }
}
