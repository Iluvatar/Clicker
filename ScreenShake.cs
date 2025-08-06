using Godot;
using System;

public partial class ScreenShake : Node2D
{
    private Random _rand = new();
    private Node2D _root;
    private float _currentStrength = 0;

    public float Strength = 0;
    public float Ease = 0;

    public void Initialize(Node2D root)
    {
        _root = root;
    }

    public void SetTarget(float strength, float ease=0)
    {
        Strength = strength;
        Ease = ease;
    }

    public void Reset()
    {
        Strength = 0;
        _currentStrength = 0;
        _root.Position = new Vector2(0, 0);
    }

    public override void _Process(double delta)
    {
        if (Ease > 0)
        {
            _currentStrength += (Strength - _currentStrength) * Ease * (float)delta;
        }
        else
        {
            _currentStrength = Strength;
        }

        if (_currentStrength > 0)
        {
            float x = (float)_rand.NextDouble() * _currentStrength * 2 - _currentStrength;
            float y = (float)_rand.NextDouble() * _currentStrength * 2 - _currentStrength;
            _root.Position = new Vector2(x, y);
        }
    }
}
