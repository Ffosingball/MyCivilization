using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WorldSettings", menuName = "Scriptable Objects/WorldSettings")]
public class WorldSettings : ScriptableObject
{
    public int worldWidth;
    public int worldHeight;
    public int worldSeed;
    public List<string> topCellNames = new List<string>();
    public List<string> downCellNames = new List<string>();
    public List<Sprite> topCellSprites = new List<Sprite>();
    public List<Sprite> downCellSprites = new List<Sprite>();
    public float waterMapScale, waterMapExponent, waterDeepLevel, waterShallowLevel, secondaryNoiseMultiplier, lakesMultiplier, lakesExponent;
    public float temperatureMapScale, temperatureRandomnessDivider, coldLevel, warmLevel, hotLevel, temperatureMapExponent, desertLevel;
    public bool useSecondaryNoiseWater = false;
    public float heightMapScale, heightMountainsLevel, heightMountainsOrHillsLevel, heightHillsLevel, heightMapExponent;
    public float biomesMapScale, biomesForestLevel, biomesMiddleLevel, biomesMapExponent;
    public float islandChance, otherThingsChance, lakesChance, rareCellsChance, hillsChance;
    public float riverAppearChance;
    public int distanceBetweenRiversStarts, minNewLakeSize, maxNewLakeSize;
    public List<string> topRiversNames = new List<string>();
    public List<string> downRiversNames = new List<string>();
    public List<Sprite> topRiversSprites = new List<Sprite>();
    public List<Sprite> downRiversSprites = new List<Sprite>();
}
