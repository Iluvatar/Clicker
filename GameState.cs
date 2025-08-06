using System;
using System.Collections.Generic;
using System.Text;

public class GameState
{
    private SortedDictionary<String, String> _state { get; init; }

    public GameState()
    {
        _state = new();
    }

    public String this[String s]
    {
        get => _state[s];
        set => _state[s] = value;
    }

    public void Ensure(String key, String val)
    {
        _state.TryAdd(key, val);
    }

    public String ToString()
    {
        var sb = new StringBuilder();
        foreach (var pair in _state)
        {
            sb.Append($"{pair.Key} {pair.Value}\n");
        }
        return sb.ToString();
    }
}
