
using System.Collections.Generic;
using UnityEngine;

public static class GameConstants
{
    public const float xOffset = 1f;
    public const float yOffset = 1.74f;
    public const float yOffsetAdd = 0.26f;
    public static Dictionary<int, float> yBordersOffset = new Dictionary<int, float>
    {
        { 0, -0.65f },
        { 60, 0.2f },
        { 120, 0.12f },
        { 180, 0.97f },
        { 240, 0.12f },
        { 300, 0.2f }
    };
    public static Dictionary<int, float> xBordersOffset = new Dictionary<int, float>
    {
        { 0, -0.03f },
        { 60, 0.41f },
        { 120, 0.41f },
        { 180, -0.03f },
        { 240, -0.48f },
        { 300, -0.5f }
    };
    public static string[] colorPull = new string[] {
        "#696969", "#7f0000", "#808000", "#483d8b",
     "#008000", "#008b8b", "#000080", "#8fbc8f",
    "#800080", "#b03060", "#ff4500", "#ff8c00",
    "#ffd700", "#deb887", "#00ff00", "#00ff7f",
    "#dc143c", "#00ffff", "#00bfff", "#0000ff",
    "#a020f0", "#adff2f", "#da70d6", "#b0c4de",
    "#1e90ff", "#fa8072", "#90ee90", "#ff1493",
    "#7b68ee", "#ffb6c1"};
}
