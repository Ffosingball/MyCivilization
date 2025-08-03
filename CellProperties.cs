using UnityEngine;
using System.Collections.Generic;

public static class CellProperties
{
    public static HashSet<GameObject> passable = new HashSet<GameObject>();
    public static Dictionary<string, GameObject> civilizations = new Dictionary<string, GameObject>();
    public static HashSet<GameObject> occupiedCells = new HashSet<GameObject>();
    public static Dictionary<string, Dictionary<string, GameObject>> borders = new Dictionary<string, Dictionary<string, GameObject>>();
    public static Dictionary<string, GameObject> allCells = new Dictionary<string, GameObject>();
    public static HashSet<GameObject> drinkingWater = new HashSet<GameObject>();
    public static HashSet<GameObject> riversStart = new HashSet<GameObject>();
    public static HashSet<GameObject> impassable = new HashSet<GameObject>();
    public static HashSet<GameObject> swimable = new HashSet<GameObject>();
    public static HashSet<GameObject> shore = new HashSet<GameObject>();

    public static void ClearAllStructures()
    {
        allCells = new Dictionary<string, GameObject>();
        riversStart = new HashSet<GameObject>();
        drinkingWater = new HashSet<GameObject>();
        occupiedCells = new HashSet<GameObject>();
        civilizations = new Dictionary<string, GameObject>();
        borders = new Dictionary<string, Dictionary<string, GameObject>>();
        passable = new HashSet<GameObject>();
        impassable = new HashSet<GameObject>();
        swimable = new HashSet<GameObject>();
        shore = new HashSet<GameObject>();
    }
}
