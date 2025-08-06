using Godot;
using System;
using System.Collections.Generic;

public partial class Inventory : Node2D
{
    public List<Item> items = new();
    public Item ActiveItem;

    private Label _messageDisplay;
    private Timer _messageTimer;

    private AudioEngine _audioEngine;

    public override void _Ready()
    {
        _messageDisplay = GetNode<Label>("Message");
        _messageTimer = GetNode<Timer>("Message/Timer");

        _messageTimer.Timeout += clearMessage;
    }

    public void Initialize(AudioEngine audioEngine)
    {
        _audioEngine = audioEngine;
        ClearItems();
    }

    public void ClearItems()
    {
        foreach (var node in GetNode("Items").GetChildren())
        {
            node.QueueFree();
        }
    }

    public void AddItem(Item.Id itemId, bool withSound=true)
    {
        if (withSound)
        {
            _audioEngine.PlaySound(AudioEngine.Sound.GainItem);
        }

        var itemScene = GD.Load<PackedScene>($"res://Item.tscn");
        var item = itemScene.Instantiate<Item>();
        GetNode("Items").AddChild(item);
        item.Initialize(itemId);
        ArrangeItems();

        var hitbox = item.GetNode<ClickableArea>("Hitbox");
        hitbox.Clicked += () => OnItemClicked(item);
    }

    public void ConsumeActiveItem()
    {
        GetNode("Items").RemoveChild(ActiveItem);
        ActiveItem.QueueFree();
        ActiveItem = null;
        ArrangeItems();
    }

    public void ArrangeItems()
    {
        float offset = 100;
        float center = 360;
        int numItems = GetNode("Items").GetChildren().Count;

        int index = 0;
        foreach (var node in GetNode("Items").GetChildren())
        {
            float start = -((float)numItems - 1) / 2 * offset;
            float x = center + start + index * offset;
            ((Item)node).BasePosition = new Vector2(x, 840);
            index++;
        }
    }

    public void OnItemClicked(Item item)
    {
        if (item.IsActive)
        {
            ActiveItem = null;
            item.IsActive = false;
        }
        else
        {
            if (ActiveItem != null) ActiveItem.IsActive = false;
            ActiveItem = item;
            item.IsActive = true;
        }
    }

    public void DisplayMessage(String message)
    {
        _messageDisplay.Text = message;
        _messageDisplay.Size = _messageDisplay.GetMinimumSize();
        _messageDisplay.Position = new Vector2(360 - _messageDisplay.Size.X / 2, 740);
        _messageTimer.Start();
    }

    private void clearMessage()
    {
        _messageDisplay.Text = "";
    }
}
