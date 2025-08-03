using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
using TMPro;


public class WorldGenerator : MonoBehaviour
{
    [SerializeField]
    private GameObject cellUp, cellDown, river, riverBlock, riverStart, riverEnd, riverAnother;
    [SerializeField]
    private WorldSettings worldSettings;
    [SerializeField]
    private MapManager mapManager;
    [SerializeField]
    private SpriteRenderer waterMap, temperatureMap, heightMap, biomesMap, originalWaterMap;
    [SerializeField]
    private GameManager gameManager;
    [SerializeField]
    private TMP_InputField seedText, seedText2;
    [SerializeField]
    private TMP_Text seedErrorText, seedErrorText2;
    [SerializeField]
    private GameObject loadingScreen;
    [SerializeField]
    private TMP_Text mainActionText, stageNumberText, stageNameText, commentsText;

    private float[,] waterMapValues, temperatureMapValues, heightMapValues, biomesMapValues, waterMapValuesOriginal, heightMapValuesOriginal;
    private List<GameObject> riversLocations, allRiversStarts;
    private HashSet<GameObject> allLakesLocations;
    private bool waterMapDone = false, temperatureMapDone = false, heightMapDone = false, biomesMapDone = false, convertingDone = false, mapIsClear = false, worldGenerated = false, riversGenerated = false, riversTexturesGenerated = false, riversCellsChanged = false;


    private void Start()
    {
        initializeEmptyMaps();
        loadingScreen.SetActive(false);
    }


    public IEnumerator generateRandomWorld()
    {
        loadingScreen.SetActive(true);
        mainActionText.text = "Generating random world...";
        stageNumberText.text = "1/1";
        stageNameText.text = "Generating random cells";

        if (worldSettings.worldSeed == 0)
            Debug.Log("Seed has not been created!");
        else
        {
            StartCoroutine(ClearMapsAndWorld());
            while (!mapIsClear)
                yield return null;

            bool isUp;
            int counter = 0;
            System.Random rng = new System.Random(worldSettings.worldSeed);

            for (int y = 0; y < worldSettings.worldHeight; y++)
            {
                isUp = y % 2 == 0 ? false : true;
                for (int x = 0; x < worldSettings.worldWidth; x++)
                {
                    GameObject newCell;

                    newCell = mapManager.createCell(cellUp, cellDown, x, y, -0.001f * (x + 1) * (worldSettings.worldHeight - y + 1), isUp);
                    //Debug.Log(-0.001f * x * y);

                    UniqueCellProperties cellProperties = newCell.GetComponent<UniqueCellProperties>();
                    cellProperties.cellUp = isUp;
                    cellProperties.xCoord = x;
                    cellProperties.yCoord = y;
                    cellProperties.id = counter;

                    int type = rng.Next(0, worldSettings.topCellSprites.Count);
                    if (isUp)
                    {
                        cellProperties.cellType = worldSettings.topCellNames[type];
                        newCell.GetComponent<SpriteRenderer>().sprite = worldSettings.topCellSprites[type];
                    }
                    else
                    {
                        cellProperties.cellType = worldSettings.downCellNames[type];
                        newCell.GetComponent<SpriteRenderer>().sprite = worldSettings.downCellSprites[type];
                    }

                    //Debug.Log(x + ";" + y);
                    commentsText.text = x + ";" + y;
                    CellProperties.allCells.Add(x + ";" + y, newCell);

                    isUp = !isUp;
                    //Debug.Log(x + ", " + y);

                    if (x % 100 == 0)
                        yield return null;

                    counter++;
                }

                yield return null;
            }

            mapIsClear = false;
            loadingScreen.SetActive(false);
            Debug.Log("World generation done!");
        }
    }


    private void initializeEmptyMaps()
    {
        waterMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        temperatureMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        heightMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        biomesMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        waterMapValuesOriginal = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        heightMapValuesOriginal = new float[worldSettings.worldWidth, worldSettings.worldHeight];
    }


    public IEnumerator GenerateWorld()
    {
        //Add check to reset world and dictionary if world is regenarating
        if (worldSettings.worldSeed == 0)
            Debug.Log("Seed has not been created!");
        else
        {
            loadingScreen.SetActive(true);
            mainActionText.text = "Deleting previous world...";
            stageNumberText.text = "1/1";
            stageNameText.text = "Deleting all cells";
            //Debug.Log("1 " + heightMapValues.Length);
            StartCoroutine(ClearMapsAndWorld());
            while (!mapIsClear)
                yield return null;

            initializeEmptyMaps();

            mainActionText.text = "Generating world...";
            stageNumberText.text = "1/11";
            stageNameText.text = "Generating height map";
            //Height map
            StartCoroutine(GenerateHeightMap());
            while (!heightMapDone)
                yield return null;

            stageNumberText.text = "2/11";
            stageNameText.text = "Generating water map";
            //Water map
            StartCoroutine(GenerateWaterMap());
            while (!waterMapDone)
                yield return null;

            stageNumberText.text = "3/11";
            stageNameText.text = "Convert height map into water map";
            StartCoroutine(ConvertHeightIntoWaterMap());
            while (!convertingDone)
                yield return null;

            //calcSum(waterMapValues);
            if (gameManager.showMaps)
            {
                waterMap.sprite = GenerateTexture(waterMapValues);
                originalWaterMap.sprite = GenerateTexture(waterMapValuesOriginal);
            }

            if (gameManager.showMaps)
                heightMap.sprite = GenerateTexture(heightMapValues);

            stageNumberText.text = "4/11";
            stageNameText.text = "Generating temperature map";
            //Temperature map
            StartCoroutine(GenerateTemperatureMap());
            while (!temperatureMapDone)
                yield return null;

            if (gameManager.showMaps)
                temperatureMap.sprite = GenerateTexture(temperatureMapValues);

            stageNumberText.text = "5/11";
            stageNameText.text = "Generating biomes map";
            //Biomes map
            StartCoroutine(GenerateBiomesMap());
            while (!biomesMapDone)
                yield return null;

            if (gameManager.showMaps)
                biomesMap.sprite = GenerateTexture(biomesMapValues);

            stageNumberText.text = "6/11";
            stageNameText.text = "Generating cells";
            //Generate world out of maps
            StartCoroutine(GenerateFinalWorld());
            while (!worldGenerated)
                yield return null;

            stageNumberText.text = "7/11";
            stageNameText.text = "Generating river's starts";
            GenerateAllRiverStarts();
            yield return null;

            stageNumberText.text = "8/11";
            stageNameText.text = "Generating river's paths";
            //Debug.Log("Well");
            StartCoroutine(GenerateRivers());
            while (!riversGenerated)
                yield return null;

            stageNumberText.text = "9/11";
            stageNameText.text = "Generating river's textures";
            StartCoroutine(GenerateRiversTextures());
            while (!riversTexturesGenerated)
                yield return null;

            stageNumberText.text = "10/11";
            stageNameText.text = "Changing some cells depending on the river's path";
            StartCoroutine(changeSomeCellsWithRivers());
            while (!riversCellsChanged)
                yield return null;

            stageNumberText.text = "11/11";
            stageNameText.text = "Getting all required groups";
            StartCoroutine(getAllRequiredGroups());

            loadingScreen.SetActive(false);
        }
    }


    private IEnumerator ClearMapsAndWorld()
    {
        waterMapDone = false;
        temperatureMapDone = false;
        heightMapDone = false;
        biomesMapDone = false;
        convertingDone = false;
        worldGenerated = false;
        riversGenerated = false;
        riversTexturesGenerated = false;
        riversCellsChanged = false;
        /*waterMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        temperatureMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        heightMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];
        biomesMapValues = new float[worldSettings.worldWidth, worldSettings.worldHeight];*/
        riversLocations = new List<GameObject>();
        allLakesLocations = new HashSet<GameObject>();
        allRiversStarts = new List<GameObject>();

        if (CellProperties.allCells.Count > 0)
        {
            int counter = 0;
            foreach (KeyValuePair<string, GameObject> cell in CellProperties.allCells)
            {
                if (cell.Value.GetComponent<UniqueRiverProperties>() != null)
                {
                    Destroy(cell.Value.GetComponent<UniqueRiverProperties>().riverTexture);
                }
                Destroy(cell.Value);
                counter++;
                commentsText.text = "Destroyed: " + counter;

                if (counter % 200 == 0)
                    yield return null;
            }
        }

        CellProperties.ClearAllStructures();

        mapIsClear = true;
        //Debug.Log("Cleared!");
        yield return null;
    }


    private IEnumerator GenerateWaterMap()
    {
        float offsetX = getNumberOutOfSeedByValues(2, 1, 0);
        float offsetY = getNumberOutOfSeedByValues(3, 2, 1);
        float secondaryOffsetX = getNumberOutOfSeedByValues(4, 3, 2);
        float secondaryOffsetY = getNumberOutOfSeedByValues(5, 4, 3);
        float lakesOffsetX = getNumberOutOfSeedByValues(8, 4, 0);
        float lakesOffsetY = getNumberOutOfSeedByValues(7, 3, 8);
        //Debug.Log("waterMap start!");
        commentsText.text = "";

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                float xCoord = ((float)x / worldSettings.worldWidth * worldSettings.waterMapScale) + offsetX;
                float yCoord = ((float)y / worldSettings.worldHeight * worldSettings.waterMapScale) + offsetY;
                float sample = Mathf.Pow(Mathf.PerlinNoise(xCoord, yCoord), worldSettings.waterMapExponent);
                waterMapValuesOriginal[x, y] = sample;

                xCoord = ((float)x / worldSettings.worldWidth * worldSettings.waterMapScale * worldSettings.lakesMultiplier) + lakesOffsetX;
                yCoord = ((float)y / worldSettings.worldHeight * worldSettings.waterMapScale * worldSettings.lakesMultiplier) + lakesOffsetY;
                float sampleLakes = Mathf.Pow(Mathf.PerlinNoise(xCoord, yCoord), worldSettings.lakesExponent);

                if (worldSettings.useSecondaryNoiseWater)
                {
                    float secXCoord = ((float)x / worldSettings.worldWidth * worldSettings.waterMapScale * worldSettings.secondaryNoiseMultiplier) + secondaryOffsetX;
                    float secYCoord = ((float)y / worldSettings.worldHeight * worldSettings.waterMapScale * worldSettings.secondaryNoiseMultiplier) + secondaryOffsetY;
                    float secSample = Mathf.Pow(Mathf.PerlinNoise(secXCoord, secYCoord), worldSettings.waterMapExponent);

                    if ((sample > worldSettings.waterShallowLevel && sampleLakes > worldSettings.waterShallowLevel) || secSample > worldSettings.waterShallowLevel)
                        sample = 1f;
                    else if ((sample > worldSettings.waterDeepLevel && sampleLakes > worldSettings.waterDeepLevel) || secSample > worldSettings.waterDeepLevel)
                        sample = 0.5f;
                    else
                        sample = 0f;
                }
                else
                {
                    if (sample > worldSettings.waterShallowLevel && sampleLakes > worldSettings.waterShallowLevel)
                        sample = 1f;
                    else if (sample > worldSettings.waterDeepLevel)
                        sample = 0.5f;
                    else
                    {
                        if (sample > worldSettings.waterShallowLevel)
                            sample = 0.5f;
                        else
                            sample = 0f;
                    }
                }

                waterMapValues[x, y] = sample;
                //Debug.Log(sample+"; "+waterMapValues[x, y]);
            }

            yield return null;
        }

        waterMapDone = true;
        //Debug.Log("waterMap end!");
    }


    private IEnumerator ConvertHeightIntoWaterMap()
    {
        commentsText.text = "";
        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                if (waterMapValues[x, y] != 1f)
                {
                    if (heightMapValues[x, y] == 1f)
                    {
                        waterMapValues[x, y] = 1f;
                        heightMapValues[x, y] = 0.66f;
                    }
                    else if (heightMapValues[x, y] == 0.66f)
                        waterMapValues[x, y] = 0.5f;
                }
                else
                {
                    if (heightMapValuesOriginal[x, y] > waterMapValuesOriginal[x, y])
                    {
                        waterMapValuesOriginal[x, y] = heightMapValuesOriginal[x, y];
                    }
                    /*else if (heightMapValues[x, y] == 0.66f)
                        waterMapValuesOriginal[x, y] += worldSettings.hillsAddition;

                    if (waterMapValuesOriginal[x, y] > 1f)
                        waterMapValuesOriginal[x, y] = 1f;*/
                }
            }

            if (y % 10 == 0)
                yield return null;
        }

        convertingDone = true;
    }


    private IEnumerator GenerateTemperatureMap()
    {
        float offsetX = getNumberOutOfSeedByValues(6, 5, 4);
        float offsetY = getNumberOutOfSeedByValues(7, 6, 5);
        //Debug.Log("temperatureMap start!");
        bool reachedMiddle = false;
        commentsText.text = "";

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                float xCoord = ((float)x / worldSettings.worldWidth * worldSettings.temperatureMapScale) + offsetX;
                float yCoord = ((float)y / worldSettings.worldHeight * worldSettings.temperatureMapScale) + offsetY;
                float change = Mathf.Pow(Mathf.PerlinNoise(xCoord, yCoord), worldSettings.temperatureMapExponent) - 0.5f;

                float sample = reachedMiddle ? Math.Abs(y - worldSettings.worldHeight) : y;
                sample /= worldSettings.worldHeight / 2;
                sample = Mathf.Clamp(sample + change / worldSettings.temperatureRandomnessDivider, 0f, 1f);

                //Debug.Log(sample+"; "+worldSettings.desertLevel);
                if (sample > worldSettings.desertLevel)
                    sample = 1.2f;
                else if (sample > worldSettings.hotLevel)
                    sample = 1f;
                else if (sample > worldSettings.warmLevel)
                    sample = 0.66f;
                else if (sample > worldSettings.coldLevel)
                    sample = 0.33f;
                else
                    sample = 0f;

                temperatureMapValues[x, y] = sample;
                //Debug.Log(sample);
            }

            if (y == worldSettings.worldHeight / 2)
                reachedMiddle = true;

            yield return null;
        }

        temperatureMapDone = true;
        //Debug.Log("temperatureMap end!");
    }


    private IEnumerator GenerateHeightMap()
    {
        float offsetX = getNumberOutOfSeedByValues(8, 7, 6);
        float offsetY = getNumberOutOfSeedByValues(8, 5, 2);
        //Debug.Log("heightMap start!");
        commentsText.text = "";

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                float xCoord = ((float)x / worldSettings.worldWidth * worldSettings.heightMapScale) + offsetX;
                float yCoord = ((float)y / worldSettings.worldHeight * worldSettings.heightMapScale) + offsetY;
                float sample = Mathf.Pow(Mathf.PerlinNoise(xCoord, yCoord), worldSettings.heightMapExponent);

                heightMapValuesOriginal[x, y] = sample;

                if (sample > worldSettings.heightMountainsLevel)
                    sample = 1f;
                else if (sample > worldSettings.heightMountainsOrHillsLevel)
                    sample = 0.66f;
                else if (sample > worldSettings.heightHillsLevel)
                    sample = 0.33f;
                else
                    sample = 0f;

                heightMapValues[x, y] = sample;
                //Debug.Log(sample);
            }

            yield return null;
        }

        heightMapDone = true;
        //Debug.Log("heightMap end!");
    }


    private IEnumerator GenerateBiomesMap()
    {
        float offsetX = getNumberOutOfSeedByValues(7, 4, 1);
        float offsetY = getNumberOutOfSeedByValues(6, 3, 0);
        //Debug.Log("biomesMap start!");
        commentsText.text = "";

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                float xCoord = ((float)x / worldSettings.worldWidth * worldSettings.biomesMapScale) + offsetX;
                float yCoord = ((float)y / worldSettings.worldHeight * worldSettings.biomesMapScale) + offsetY;
                float sample = Mathf.Pow(Mathf.PerlinNoise(xCoord, yCoord), worldSettings.biomesMapExponent);

                if (sample > worldSettings.biomesForestLevel)
                    sample = 1f;
                else if (sample > worldSettings.biomesMiddleLevel)
                    sample = 0.5f;
                else
                    sample = 0f;

                biomesMapValues[x, y] = sample;
                //Debug.Log(sample);
            }

            yield return null;
        }

        biomesMapDone = true;
        //Debug.Log("biomesMap end!");
    }


    /*9 8 7 , 1 7 8 , 2 3 6
      8 7 6   5 4 3   2 1 0*/
    private int getNumberOutOfSeedByValues(int first, int second, int third)
    {
        int firstDigit = ((worldSettings.worldSeed % (int)Math.Pow(10, 1 + first)) - (worldSettings.worldSeed % (int)Math.Pow(10, first))) / (int)Math.Pow(10, first);
        int secondDigit = ((worldSettings.worldSeed % (int)Math.Pow(10, 1 + second)) - (worldSettings.worldSeed % (int)Math.Pow(10, second))) / (int)Math.Pow(10, second);
        int thirdDigit = ((worldSettings.worldSeed % (int)Math.Pow(10, 1 + third)) - (worldSettings.worldSeed % (int)Math.Pow(10, third))) / (int)Math.Pow(10, third);

        //Debug.Log(first+""+second+""+third+": "+((firstDigit * 100) + (secondDigit * 10) + thirdDigit));
        return (firstDigit * 100) + (secondDigit * 10) + thirdDigit;
    }


    Sprite GenerateTexture(float[,] values)
    {
        Texture2D texture = new Texture2D(worldSettings.worldWidth, worldSettings.worldHeight);

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                Color color;

                if (values[x, y] <= 1)
                    color = new Color(values[x, y], values[x, y], values[x, y]);
                else
                    color = new Color(1f, 1f, 1f);
                
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        Debug.Log("Done Texture!");
        return sprite;
    }


    public void generateWorldSeed()
    {
        worldSettings.worldSeed = UnityEngine.Random.Range(100000000, 999999999);
        seedText2.text = worldSettings.worldSeed.ToString();
    }


    public void getWorldSeedFromInput2()
    {
        string text = seedText2.text;
        Debug.Log(text);

        try
        {
            worldSettings.worldSeed = Int32.Parse(text);
        }
        catch (FormatException e)
        {
            seedErrorText2.text = "Only numbers allowed in the seed!";
            worldSettings.worldSeed = 0;
        }
        catch (OverflowException e)
        {
            seedErrorText2.text = "Number is too long!";
            worldSettings.worldSeed = 0;
        }

        normaliseWorldSeed();
    }


    public void getWorldSeedFromInput()
    {
        string text = seedText.text;
        Debug.Log(text);

        try
        {
            worldSettings.worldSeed = Int32.Parse(text);
        }
        catch (FormatException e)
        {
            seedErrorText.text = "Only numbers allowed in the seed!";
            worldSettings.worldSeed = 0;
        }
        catch (OverflowException e)
        {
            seedErrorText.text = "Number is too long!";
            worldSettings.worldSeed = 0;
        }

        normaliseWorldSeed();
    }


    private void normaliseWorldSeed()
    {
        if (worldSettings.worldSeed != 0)
        {
            seedErrorText.text = "";
            seedErrorText2.text = "";

            if (worldSettings.worldSeed < 0)
            {
                worldSettings.worldSeed++;
                worldSettings.worldSeed *= -1;
            }

            if (worldSettings.worldSeed / 100000000 <= 0)
            {
                while (worldSettings.worldSeed / 100000000 <= 0)
                {
                    worldSettings.worldSeed *= 10;
                    //Debug.Log(worldSettings.worldSeed);
                }
            }

            if (worldSettings.worldSeed > 999999999)
            {
                worldSettings.worldSeed /= 10;
            }
        }

        seedText2.text = worldSettings.worldSeed.ToString();
    }


    private IEnumerator GenerateFinalWorld()
    {
        bool isUp;
        int counter = 0;
        System.Random rng = new System.Random(worldSettings.worldSeed);
        allLakesLocations = new HashSet<GameObject>();

        for (int y = 0; y < worldSettings.worldHeight; y++)
        {
            isUp = y % 2 == 0 ? false : true;
            for (int x = 0; x < worldSettings.worldWidth; x++)
            {
                GameObject newCell = mapManager.createCell(cellUp, cellDown, x, y, -0.001f * (x + 1) * (worldSettings.worldHeight - y + 1), isUp);
                //Debug.Log(-0.001f * x * y);

                UniqueCellProperties cellProperties = newCell.GetComponent<UniqueCellProperties>();
                cellProperties.cellUp = isUp;
                cellProperties.xCoord = x;
                cellProperties.yCoord = y;
                cellProperties.id = counter;

                //int type = rng.Next(0, worldSettings.topCellSprites.Count);
                //Check which propertie and sprite the cell should have to have
                if (waterMapValues[x, y] == 0f)
                {
                    int chance = rng.Next(0, 1000);

                    if (chance < worldSettings.islandChance * 1000)
                    {
                        switch (temperatureMapValues[x, y])
                        {
                            case 0f:
                                {
                                    cellProperties.cellType = "islandFrozenOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "islandFrozenOcean");
                                    CellProperties.passable.Add(newCell);
                                    break;
                                }
                            case 0.33f:
                                {
                                    cellProperties.cellType = "coldIslandDeepOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "coldIslandDeepOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 0.66f:
                                {
                                    cellProperties.cellType = "warmIslandDeepOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "warmIslandDeepOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 1f:
                                {
                                    cellProperties.cellType = "hotIslandDeepOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "hotIslandDeepOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 1.2f:
                                {
                                    cellProperties.cellType = "desertedIslandDeepOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "desertedIslandDeepOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                        }
                    }
                    else
                    {
                        if (temperatureMapValues[x, y] == 0f)
                        {
                            cellProperties.cellType = "frozenOcean";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "frozenOcean");
                            CellProperties.passable.Add(newCell);
                        }
                        else
                        {
                            cellProperties.cellType = "deepOcean";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "deepOcean");
                            CellProperties.swimable.Add(newCell);
                        }
                    }
                }
                else if (waterMapValues[x, y] == 0.5f)
                {
                    int chance = rng.Next(0, 1000);
                    bool createIsland = false, createFjords = false;

                    if (heightMapValues[x, y] == 0.66f)
                    {
                        if (nearTheCoast(x, y, isUp))
                            createFjords = true;
                        else if (chance < worldSettings.otherThingsChance * 1000)
                            createIsland = true;
                    }
                    else if (chance < worldSettings.islandChance * 1000)
                        createIsland = true;

                    if (createFjords)
                    {
                        if (temperatureMapValues[x, y] == 0f)
                        {
                            cellProperties.cellType = "frozenFjord";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "frozenFjord");
                            CellProperties.passable.Add(newCell);
                        }
                        else if (temperatureMapValues[x, y] == 0.33f)
                        {
                            cellProperties.cellType = "coldFjord";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "coldFjord");
                            CellProperties.swimable.Add(newCell);
                        }
                        else
                        {
                            cellProperties.cellType = "shallowOcean";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "shallowOcean");
                            CellProperties.swimable.Add(newCell);
                        }
                    }
                    else if (createIsland)
                    {
                        switch (temperatureMapValues[x, y])
                        {
                            case 0f:
                                {
                                    cellProperties.cellType = "islandFrozenOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "islandFrozenOcean");
                                    CellProperties.passable.Add(newCell);
                                    break;
                                }
                            case 0.33f:
                                {
                                    cellProperties.cellType = "coldIslandShallowOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "coldIslandShallowOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 0.66f:
                                {
                                    cellProperties.cellType = "warmIslandShallowOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "warmIslandShallowOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 1f:
                                {
                                    cellProperties.cellType = "hotIslandShallowOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "hotIslandShallowOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                            case 1.2f:
                                {
                                    cellProperties.cellType = "desertedIslandShallowOcean";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "desertedIslandShallowOcean");
                                    CellProperties.swimable.Add(newCell);
                                    break;
                                }
                        }
                    }
                    else
                    {
                        if (temperatureMapValues[x, y] == 0f)
                        {
                            cellProperties.cellType = "frozenOcean";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "frozenOcean");
                            CellProperties.passable.Add(newCell);
                        }
                        else
                        {
                            cellProperties.cellType = "shallowOcean";
                            newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "shallowOcean");
                            CellProperties.swimable.Add(newCell);
                        }
                    }
                }
                else
                {
                    int chance = rng.Next(0, 1000);

                    if (chance < worldSettings.lakesChance * 1000 && heightMapValues[x, y] != 1f)
                    {
                        allLakesLocations.Add(newCell);
                        switch (temperatureMapValues[x, y])
                        {
                            case 0f:
                                {
                                    cellProperties.cellType = "lakeSnow";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "lakeSnow");
                                    break;
                                }
                            case 0.33f:
                                {
                                    cellProperties.cellType = "lakeCold";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "lakeCold");
                                    break;
                                }
                            case 0.66f:
                                {
                                    cellProperties.cellType = "lakeWarm";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "lakeWarm");
                                    break;
                                }
                            case 1f:
                                {
                                    switch (biomesMapValues[x, y])
                                    {
                                        case 0f:
                                            {
                                                cellProperties.cellType = "oasis";
                                                newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "oasis");
                                                break;
                                            }
                                        case 0.5f:
                                            {
                                                cellProperties.cellType = "lakeSavanna";
                                                newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "lakeSavanna");
                                                break;
                                            }
                                        case 1f:
                                            {
                                                cellProperties.cellType = "lakeRainforest";
                                                newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "lakeRainforest");
                                                break;
                                            }
                                    }
                                    break;
                                }
                            case 1.2f:
                                { 
                                    cellProperties.cellType = "driedLake";
                                    newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, "driedLake");
                                    break;
                                }
                        }
                        CellProperties.passable.Add(newCell);
                    }
                    else
                    {
                        bool passable = true;
                        string cellType = getLandType(x, y, rng, ref passable);
                        cellProperties.cellType = cellType;
                        newCell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(isUp, cellType);

                        if (passable)
                            CellProperties.passable.Add(newCell);
                        else
                            CellProperties.impassable.Add(newCell);
                    }
                }

                //Debug.Log(x + ";" + y);
                commentsText.text = x + ";" + y;
                CellProperties.allCells.Add(x + ";" + y, newCell);

                isUp = !isUp;
                //Debug.Log(x + ", " + y);

                if (x % 50 == 0)
                    yield return null;

                counter++;
            }

            yield return null;
        }

        mapIsClear = false;
        worldGenerated = true;
    }


    private string getLandType(int x, int y, System.Random rng, ref bool passable)
    {
        bool createPlains = false, createHills = false;
        int chance;

        switch (heightMapValues[x, y])
        {
            case 0f:
                {
                    createPlains = true;
                    passable = true;
                    break;
                }
            case 0.33f:
                {
                    chance = rng.Next(0, 2);

                    if (chance == 1)
                    {
                        createPlains = true;
                    }
                    else
                    {
                        chance = rng.Next(0, 1000);

                        if (chance < worldSettings.rareCellsChance * 1000)
                        {
                            return "geothermal";
                        }
                        else
                        {
                            createHills = true;
                        }
                    }
                    passable = true;
                    break;
                }
            case 0.66f:
                {
                    chance = rng.Next(0, 2);

                    if (chance == 1)
                    {
                        chance = rng.Next(0, 1000);
                        passable = false;

                        if (chance < worldSettings.rareCellsChance * 1000)
                        {
                            return "volcano";
                        }
                        else
                        {
                            return "mountain";
                        }
                    }
                    else
                    {
                        chance = rng.Next(0, 1000);
                        passable = true;

                        if (chance < worldSettings.rareCellsChance * 1000)
                        {
                            return "geothermal";
                        }
                        else
                        {
                            createHills = true;
                        }
                    }
                    break;
                }
            case 1f:
                {
                    chance = rng.Next(0, 1000);
                    passable = false;

                    if (chance < worldSettings.rareCellsChance * 1000)
                    {
                        return "volcano";
                    }
                    else
                    {
                        return "mountain";
                    }
                }
        }

        if (createPlains)
        {
            chance = rng.Next(0, 1000);

            if (chance < worldSettings.hillsChance * 1000)
            {
                createHills = true;
            }
            else
            {
                switch (temperatureMapValues[x, y])
                {
                    case 0f:
                        {
                            return "snow";
                        }
                    case 0.33f:
                        {
                            switch (biomesMapValues[x, y])
                            {
                                case 0f:
                                    {
                                        return "taiga";
                                    }
                                case 0.5f:
                                    {
                                        chance = rng.Next(0, 2);
                                        if (chance == 1)
                                        {
                                            return "taiga";
                                        }
                                        else
                                        {
                                            return "tundra";
                                        }
                                    }
                                case 1f:
                                    {
                                        return "tundra";
                                    }
                            }
                            break;
                        }
                    case 0.66f:
                        {
                            switch (biomesMapValues[x, y])
                            {
                                case 0f:
                                    {
                                        return "steppe";
                                    }
                                case 0.5f:
                                    {
                                        chance = rng.Next(0, 3);
                                        if (chance == 0)
                                        {
                                            return "steppe";
                                        }
                                        else if (chance == 1)
                                        {
                                            return "swamp";
                                        }
                                        else
                                        {
                                            return "forest";
                                        }
                                    }
                                case 1f:
                                    {
                                        return "forest";
                                    }
                            }
                            break;
                        }
                    case 1f:
                        {
                            switch (biomesMapValues[x, y])
                            {
                                case 0f:
                                    {
                                        chance = rng.Next(0, 2);

                                        if (chance == 1)
                                        {
                                            return "desert";
                                        }
                                        else
                                        {
                                            return "semidesert";
                                        }
                                    }
                                case 0.5f:
                                    {
                                        return "savanna";
                                    }
                                case 1f:
                                    {
                                        return "rainforest";
                                    }
                            }
                            break;
                        }
                    case 1.2f:
                        {
                            return "desert";
                        }
                }
            }
        }

        if (createHills)
        {
            switch (temperatureMapValues[x, y])
            {
                case 0f:
                    {
                        return "hillySnow";
                    }
                case 0.33f:
                    {
                        switch (biomesMapValues[x, y])
                        {
                            case 0f:
                                {
                                    return "hillyTaiga";
                                }
                            case 0.5f:
                                {
                                    chance = rng.Next(0, 2);
                                    if (chance == 1)
                                    {
                                        return "hillyTaiga";
                                    }
                                    else
                                    {
                                        return "hillyTundra";
                                    }
                                }
                            case 1f:
                                {
                                    return "hillyTundra";
                                }
                        }
                        break;
                    }
                case 0.66f:
                    {
                        switch (biomesMapValues[x, y])
                        {
                            case 0f:
                                {
                                    return "hillySteppe";
                                }
                            case 0.5f:
                                {
                                    chance = rng.Next(0, 2);
                                    if (chance == 0)
                                    {
                                        return "hillySteppe";
                                    }
                                    else
                                    {
                                        return "hillyForest";
                                    }
                                }
                            case 1f:
                                {
                                    return "hillyForest";
                                }
                        }
                        break;
                    }
                case 1f:
                    {
                        switch (biomesMapValues[x, y])
                        {
                            case 0f:
                                {
                                    chance = rng.Next(0, 2);

                                    if (chance == 1)
                                    {
                                        return "hillyDesert";
                                    }
                                    else
                                    {
                                        return "hillySemidesert";
                                    }
                                }
                            case 0.5f:
                                {
                                    return "hillySavanna";
                                }
                            case 1f:
                                {
                                    return "hillyRainforest";
                                }
                        }
                        break;
                    }
                case 1.2f:
                    {
                        return "hillyDesert";
                    }
            }
        }

        return "";
    }


    private Sprite getSpriteByDirection(bool isUp, string name)
    {
        //Debug.Log(name);
        if (isUp)
        {
            return worldSettings.topCellSprites[worldSettings.topCellNames.IndexOf(name)];
        }
        else
        {
            return worldSettings.downCellSprites[worldSettings.downCellNames.IndexOf(name)];
        }
    }


    private bool nearTheCoast(int x, int y, bool isUp)
    {
        if (x != 0)
        {
            if (waterMapValues[x - 1, y] == 1f)
                return true;
        }

        if (x > 1)
        {
            if (waterMapValues[x - 2, y] == 1f)
                return true;
        }

        if (x != worldSettings.worldWidth - 1)
        {
            if (waterMapValues[x + 1, y] == 1f)
                return true;
        }

        if (x < worldSettings.worldWidth - 2)
        {
            if (waterMapValues[x + 2, y] == 1f)
                return true;
        }

        if (y != worldSettings.worldHeight - 1)
        {
            if (waterMapValues[x, y + 1] == 1f)
                return true;

            if (x != 0)
            {
                if (waterMapValues[x - 1, y + 1] == 1f)
                    return true;
            }

            if (x != worldSettings.worldWidth - 1)
            {
                if (waterMapValues[x + 1, y + 1] == 1f)
                    return true;
            }
        }

        if (y != 0)
        {
            if (waterMapValues[x, y - 1] == 1f)
                return true;

            if (x != 0)
            {
                if (waterMapValues[x - 1, y - 1] == 1f)
                    return true;
            }

            if (x != worldSettings.worldWidth - 1)
            {
                if (waterMapValues[x + 1, y - 1] == 1f)
                    return true;
            }
        }

        if (isUp)
        {
            if (y != worldSettings.worldHeight - 1)
            {
                if (x > 1)
                {
                    if (waterMapValues[x - 2, y + 1] == 1f)
                        return true;
                }

                if (x < worldSettings.worldWidth - 2)
                {
                    if (waterMapValues[x + 2, y + 1] == 1f)
                        return true;
                }
            }
        }
        else
        {
            if (y != 0)
            {
                if (x > 1)
                {
                    if (waterMapValues[x - 2, y - 1] == 1f)
                        return true;
                }

                if (x < worldSettings.worldWidth - 2)
                {
                    if (waterMapValues[x + 2, y - 1] == 1f)
                        return true;
                }
            }
        }

        return false;
    }


    private IEnumerator GenerateRivers()
    {
        System.Random rng = new System.Random(worldSettings.worldSeed);
        int numOfRivers = allRiversStarts.Count();
        riversLocations = new List<GameObject>();

        UniqueRiverProperties riverProperties;

        for (int i = 0; i < numOfRivers; i++)
        {
            //riversLocations.Add(CellProperties.riverStart[rng.Next(0, CellProperties.riverStart.Count-1)]);
            //CellProperties.riverStart.Remove(riversLocations[riversLocations.Count - 1]);
            //riversLocations.Add(CellProperties.allCells[rng.Next(0, worldSettings.worldWidth - 1) + ";" + rng.Next(0, worldSettings.worldHeight - 1)]);
            int nextStart = rng.Next(0, allRiversStarts.Count);
            int length = 0;

            if (CellProperties.drinkingWater.Contains(allRiversStarts[nextStart]))
            {
                allRiversStarts.RemoveAt(nextStart);
            }
            else
            {
                UniqueCellProperties cellPropertiesStart = allRiversStarts[nextStart].GetComponent<UniqueCellProperties>();

                if (waterMapValues[cellPropertiesStart.xCoord, cellPropertiesStart.yCoord] != 1)
                {
                    allRiversStarts.RemoveAt(nextStart);
                }
                else
                {
                    riversLocations.Add(allRiversStarts[nextStart]);
                    allRiversStarts.Remove(riversLocations[riversLocations.Count - 1]);

                    CellProperties.drinkingWater.Add(riversLocations[riversLocations.Count - 1]);

                    if (gameManager.showRiverPlaces)
                        mapManager.createInTheCell(riverStart, cellPropertiesStart.xCoord, cellPropertiesStart.yCoord, (-0.001f * (cellPropertiesStart.xCoord + 1) * (worldSettings.worldHeight - cellPropertiesStart.yCoord + 1)) - 1);

                    if (riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>() == null)
                        riverProperties = riversLocations[riversLocations.Count - 1].AddComponent<UniqueRiverProperties>();
                    else
                    {
                        //Debug.Log("Second addition!");
                        riverProperties = riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>();
                    }
                    riverProperties.riverNum = i;
                    riverProperties.type = "S";
                    riverProperties.id = riversLocations.Count - 1;
                    //0 - northwest, 1 - northeast, 2 - east, 3 - southeast, 4 - southwest, 5 - west

                    bool reachedWaterCell = false;

                    while (!reachedWaterCell)
                    {
                        UniqueCellProperties cellProperties = riversLocations[riversLocations.Count - 1].GetComponent<UniqueCellProperties>();
                        //Debug.Log("coord: " + cellProperties.xCoord + ";" + cellProperties.yCoord);

                        float lowest = 1f;
                        string cellToGo = "N";
                        //Debug.Log(cellToGo);
                        if (cellProperties.cellUp)
                        {
                            if (cellProperties.yCoord != worldSettings.worldHeight - 1)
                            {
                                lowest = waterMapValuesOriginal[cellProperties.xCoord, cellProperties.yCoord + 1];
                                cellToGo = "U";
                            }
                        }
                        else
                        {
                            if (cellProperties.yCoord != 0)
                            {
                                lowest = waterMapValuesOriginal[cellProperties.xCoord, cellProperties.yCoord - 1];
                                cellToGo = "D";
                            }
                        }

                        if (cellProperties.xCoord != 0)
                        {
                            if (lowest > waterMapValuesOriginal[cellProperties.xCoord - 1, cellProperties.yCoord])
                            {
                                lowest = waterMapValuesOriginal[cellProperties.xCoord - 1, cellProperties.yCoord];
                                cellToGo = "L";
                            }
                        }

                        if (cellProperties.xCoord != worldSettings.worldWidth - 1)
                        {
                            if (lowest > waterMapValuesOriginal[cellProperties.xCoord + 1, cellProperties.yCoord])
                            {
                                lowest = waterMapValuesOriginal[cellProperties.xCoord + 1, cellProperties.yCoord];
                                cellToGo = "R";
                            }
                        }

                        //Debug.Log(cellToGo);
                        switch (cellToGo)
                        {
                            case "U":
                                reachedWaterCell = addCellToRiverList(cellProperties.xCoord, cellProperties.yCoord + 1, i, riversLocations.Count - 1);
                                break;
                            case "D":
                                reachedWaterCell = addCellToRiverList(cellProperties.xCoord, cellProperties.yCoord - 1, i, riversLocations.Count - 1);
                                break;
                            case "L":
                                reachedWaterCell = addCellToRiverList(cellProperties.xCoord - 1, cellProperties.yCoord, i, riversLocations.Count - 1);
                                break;
                            case "R":
                                reachedWaterCell = addCellToRiverList(cellProperties.xCoord + 1, cellProperties.yCoord, i, riversLocations.Count - 1);
                                break;
                            default:
                                //Debug.Log("None");
                                reachedWaterCell = true;

                                if (gameManager.showRiverPlaces)
                                    mapManager.createInTheCell(riverEnd, cellProperties.xCoord, cellProperties.yCoord, (-0.001f * (cellProperties.xCoord + 1) * (worldSettings.worldHeight - cellProperties.yCoord + 1)) - 2);
                                break;
                        }

                        //Debug.Log("C: " + counter + "; l: " + lowest);
                        length++;

                        if (length > 300)
                            reachedWaterCell = true;
                    }
                }
            }

            if (i % 20 == 0)
                yield return null;

            //Debug.Log("River: " + i + "; Length: " + length);
            commentsText.text = "River: "+i;
        }

        riversGenerated = true;
    }


    private bool addCellToRiverList(int x, int y, int riverNum, int prevId)
    {
        bool reachedWaterCell = false;
        //Debug.Log("coord: " + x + ";" + y);
        string type = "";

        if (waterMapValues[x, y] != 1)
        {
            riversLocations.Add(CellProperties.allCells[x + ";" + y]);
            reachedWaterCell = true;
            //Debug.Log("Water");
            type = "E";

            if (gameManager.showRiverPlaces)
                mapManager.createInTheCell(riverEnd, x, y, (-0.001f * (x + 1) * (worldSettings.worldHeight - y + 1)) - 2);
        }
        else if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + y]))
        {
            if (!(CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().riverNum == riverNum))
            {
                type = "";
                //riversLocations.Add(CellProperties.allCells[x + ";" + y]);
                if (CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().type == "S")
                {
                    CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().type = "C";
                    CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().idOfPrevRiver = prevId;
                }
                else
                    CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().type = "A";
                reachedWaterCell = true;

                //Debug.Log("Another river");

                bool riverRenumbered = false;
                int counter = 1;
                while (!riverRenumbered)
                {
                    if (riversLocations[riversLocations.Count - counter].GetComponent<UniqueRiverProperties>().type == "S")
                        riverRenumbered = true;

                    riversLocations[riversLocations.Count - counter].GetComponent<UniqueRiverProperties>().riverNum = CellProperties.allCells[x + ";" + y].GetComponent<UniqueRiverProperties>().riverNum;

                    counter++;
                    //Debug.Log("ren: " + counter);
                }

                if (gameManager.showRiverPlaces)
                    mapManager.createInTheCell(riverAnother, x, y, (-0.001f * (x + 1) * (worldSettings.worldHeight - y + 1)) - 2.5f);
            }
            else
            {
                type = "";
                //Debug.Log("New lake created!");
                reachedWaterCell = true;

                CellProperties.drinkingWater.Remove(riversLocations[riversLocations.Count - 1]);
                riversLocations.RemoveAt(riversLocations.Count - 1);

                UniqueCellProperties cellProperties = riversLocations[riversLocations.Count - 1].GetComponent<UniqueCellProperties>();

                if (riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>().type == "S")
                {
                    riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>().type = "N";
                    CellProperties.drinkingWater.Remove(riversLocations[riversLocations.Count - 1]);
                }
                else
                {
                    riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>().type = "E";
                    CellProperties.drinkingWater.Remove(riversLocations[riversLocations.Count - 1]);
                }

                if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] != 0)
                {
                    if (CellProperties.passable.Contains(riversLocations[riversLocations.Count - 1]))
                        CellProperties.passable.Remove(riversLocations[riversLocations.Count - 1]);

                    if (CellProperties.impassable.Contains(riversLocations[riversLocations.Count - 1]))
                        CellProperties.impassable.Remove(riversLocations[riversLocations.Count - 1]);

                    riversLocations[riversLocations.Count - 1].GetComponent<UniqueCellProperties>().cellType = "shallowOcean";
                    riversLocations[riversLocations.Count - 1].GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "shallowOcean");
                    CellProperties.swimable.Add(riversLocations[riversLocations.Count - 1]);
                }
                else
                {
                    if (CellProperties.swimable.Contains(riversLocations[riversLocations.Count - 1]))
                        CellProperties.swimable.Remove(riversLocations[riversLocations.Count - 1]);

                    if (CellProperties.impassable.Contains(riversLocations[riversLocations.Count - 1]))
                        CellProperties.impassable.Remove(riversLocations[riversLocations.Count - 1]);

                    riversLocations[riversLocations.Count - 1].GetComponent<UniqueCellProperties>().cellType = "frozenOcean";
                    riversLocations[riversLocations.Count - 1].GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "frozenOcean");
                    CellProperties.passable.Add(riversLocations[riversLocations.Count - 1]);
                }
                heightMapValues[cellProperties.xCoord, cellProperties.yCoord] = 0.33f;
                waterMapValues[cellProperties.xCoord, cellProperties.yCoord] = 0.5f;

                int xCell = cellProperties.xCoord, yCell = cellProperties.yCoord;
                int sign = 1, counter = 1, counterWas = 1;
                bool changeX = true;
                System.Random rng = new System.Random(worldSettings.worldSeed);

                int lakeSize = rng.Next(worldSettings.minNewLakeSize, worldSettings.maxNewLakeSize);

                for (int i = 0; i < lakeSize; i++)
                {
                    getNextPosition(ref sign, ref counter, ref counterWas, ref changeX, ref xCell, ref yCell);
                    //Debug.Log("Check for available spot!");

                    while (CellProperties.drinkingWater.Contains(CellProperties.allCells[xCell + ";" + yCell]) || waterMapValues[xCell, yCell] != 1)
                    {
                        getNextPosition(ref sign, ref counter, ref counterWas, ref changeX, ref xCell, ref yCell);
                        //Debug.Log("Check for available spot!");
                    }

                    UniqueCellProperties newCellProperties = CellProperties.allCells[xCell + ";" + yCell].GetComponent<UniqueCellProperties>();
                    if (temperatureMapValues[xCell, yCell] != 0)
                    {
                        if (CellProperties.passable.Contains(CellProperties.allCells[xCell + ";" + yCell]))
                            CellProperties.passable.Remove(CellProperties.allCells[xCell + ";" + yCell]);

                        if (CellProperties.impassable.Contains(CellProperties.allCells[xCell + ";" + yCell]))
                            CellProperties.impassable.Remove(CellProperties.allCells[xCell + ";" + yCell]);

                        newCellProperties.cellType = "shallowOcean";
                        CellProperties.allCells[xCell + ";" + yCell].GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(newCellProperties.cellUp, "shallowOcean");
                        CellProperties.swimable.Add(CellProperties.allCells[xCell + ";" + yCell]);
                    }
                    else
                    {
                        if (CellProperties.swimable.Contains(CellProperties.allCells[xCell + ";" + yCell]))
                            CellProperties.swimable.Remove(CellProperties.allCells[xCell + ";" + yCell]);

                        if (CellProperties.impassable.Contains(CellProperties.allCells[xCell + ";" + yCell]))
                            CellProperties.impassable.Remove(CellProperties.allCells[xCell + ";" + yCell]);

                        newCellProperties.cellType = "frozenOcean";
                        CellProperties.allCells[xCell + ";" + yCell].GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(newCellProperties.cellUp, "frozenOcean");
                        CellProperties.passable.Add(CellProperties.allCells[xCell + ";" + yCell]);
                    }

                    heightMapValues[xCell, yCell] = 0.33f;
                    waterMapValues[xCell, yCell] = 0.5f;
                }
            }
        }
        else
        {
            type = "U";
            riversLocations.Add(CellProperties.allCells[x + ";" + y]);
            CellProperties.drinkingWater.Add(CellProperties.allCells[x + ";" + y]);

            if (gameManager.showRiverPlaces)
                mapManager.createInTheCell(riverBlock, x, y, (-0.001f * (x + 1) * (worldSettings.worldHeight - y + 1)) - 1);
        }

        if (type != "")
        {
            UniqueRiverProperties riverProperties;
            if (riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>() == null)
                riverProperties = riversLocations[riversLocations.Count - 1].AddComponent<UniqueRiverProperties>();
            else
            {
                //Debug.Log("Second addition!");
                riverProperties = riversLocations[riversLocations.Count - 1].GetComponent<UniqueRiverProperties>();
            }

            riverProperties.riverNum = riverNum;
            riverProperties.type = type;
            riverProperties.id = riversLocations.Count - 1;
        }

        return reachedWaterCell;
    }


    private void getNextPosition(ref int sign, ref int counter, ref int counterWas, ref bool changeX, ref int x, ref int y)
    {
        if (changeX)
            x += 1 * sign;
        else
            y += 1 * sign;

        counter--;

        if (counter == 0)
        {
            if (changeX)
            {
                changeX = false;
                sign = -sign;
                counter = counterWas;
            }
            else
            {
                changeX = true;
                counterWas++;
                counter = counterWas;
            }
        }

        if (x < 0 || x > worldSettings.worldWidth - 1 || y < 0 || y > worldSettings.worldHeight - 1)
            getNextPosition(ref sign, ref counter, ref counterWas, ref changeX, ref x, ref y);
    }


    private void GenerateAllRiverStarts()
    {
        System.Random rng = new System.Random(worldSettings.worldSeed);
        allRiversStarts = new List<GameObject>();
        commentsText.text = "";

        for (int x = 2; x < worldSettings.worldWidth; x += worldSettings.distanceBetweenRiversStarts)
        {
            for (int y = 2; y < worldSettings.worldHeight; y += worldSettings.distanceBetweenRiversStarts)
            {
                int chance = rng.Next(0, 100);

                if (chance < worldSettings.riverAppearChance * 100)
                {
                    int xAdd = rng.Next(-1, 2);
                    //Debug.Log(xAdd);
                    int yAdd = rng.Next(-1, 2);

                    if (waterMapValues[x + xAdd, y + yAdd] == 1f)
                        allRiversStarts.Add(CellProperties.allCells[(x + xAdd) + ";" + (y + yAdd)]);
                }
            }
        }

        CellProperties.riversStart = new HashSet<GameObject>(allRiversStarts);
    }


    private IEnumerator GenerateRiversTextures()
    {
        for (int i = 0; i < riversLocations.Count; i++)
        {
            UniqueRiverProperties riverProperties = riversLocations[i].GetComponent<UniqueRiverProperties>();
            UniqueCellProperties cellProperties = riversLocations[i].GetComponent<UniqueCellProperties>();
            riverProperties.riverTexture = mapManager.createCell(cellUp, cellDown, cellProperties.xCoord, cellProperties.yCoord, -0.001f * (cellProperties.xCoord + 1) * (worldSettings.worldHeight - cellProperties.yCoord + 1) - 1, cellProperties.cellUp);
            Destroy(riverProperties.riverTexture.GetComponent<PolygonCollider2D>());

            //Debug.Log(riverProperties.type);
            switch (riverProperties.type)
            {
                case "S":
                    {
                        bool passedBothChecks = false;

                        if (i != riversLocations.Count - 1)
                        {
                            UniqueCellProperties nextCellProperties = riversLocations[i + 1].GetComponent<UniqueCellProperties>();
                            UniqueRiverProperties nextRiverProperties = riversLocations[i + 1].GetComponent<UniqueRiverProperties>();

                            if (nextRiverProperties.type != "S" && nextRiverProperties.type != "C" && nextRiverProperties.type != "N")
                            {
                                if (cellProperties.xCoord - nextCellProperties.xCoord > 0)
                                {
                                    if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "frozenLeftStart");
                                    else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "driedLeftStart");
                                    else
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "LeftStart");
                                }
                                else if (cellProperties.xCoord - nextCellProperties.xCoord < 0)
                                {
                                    if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "frozenRightStart");
                                    else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "driedRightStart");
                                    else
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "RightStart");
                                }
                                else
                                {
                                    if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "frozenVerticalStart");
                                    else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "driedVerticalStart");
                                    else
                                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "VerticalStart");
                                }

                                passedBothChecks = true;
                            }
                        }

                        if (!passedBothChecks)
                        {
                            string key = findRiverNeighbourLocationByCoords(cellProperties.xCoord, cellProperties.yCoord, riverProperties.riverNum, cellProperties.cellUp, "");

                            if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                                key = "frozen" + key;
                            else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                                key = "dried" + key;

                            key = key + "Start";
                            riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, key);
                        }
                        break;
                    }
                case "A":
                    {
                        if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                            riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "frozenAllSides");
                        else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                            riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "driedAllSides");
                        else
                            riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, "allSides");
                        break;
                    }
                case "U":
                    {
                        string key1 = findRiverNeighbourLocation(i, -1, riverProperties.riverNum);
                        string key2;

                        if (i != riversLocations.Count - 1)
                            key2 = findRiverNeighbourLocation(i, 1, riverProperties.riverNum, key1);
                        else
                            key2 = findRiverNeighbourLocationByCoords(cellProperties.xCoord, cellProperties.yCoord, riverProperties.riverNum, cellProperties.cellUp, key1);

                        string key12 = key1 + key2 + "Sides";
                        string key21 = key2 + key1 + "Sides";

                        if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                        {
                            key12 = "frozen" + key12;
                            key21 = "frozen" + key21;
                        }
                        else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                        {
                            key12 = "dried" + key12;
                            key21 = "dried" + key21;
                        }

                        //Debug.Log(cellProperties.xCoord + ";" + cellProperties.yCoord);
                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, key12, key21);
                        break;
                    }
                case "E":
                    {
                        Destroy(riverProperties.riverTexture);
                        break;
                    }
                case "N":
                    {
                        Destroy(riverProperties.riverTexture);
                        break;
                    }
                case "C":
                    {
                        string key1 = findRiverNeighbourLocation(i, 1, riverProperties.riverNum);
                        string key2 = findRiverNeighbourLocationByID(cellProperties.xCoord, cellProperties.yCoord, riverProperties.idOfPrevRiver, cellProperties.cellUp);

                        string key12 = key1 + key2 + "Sides";
                        string key21 = key2 + key1 + "Sides";

                        if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                        {
                            key12 = "frozen" + key12;
                            key21 = "frozen" + key21;
                        }
                        else if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
                        {
                            key12 = "dried" + key12;
                            key21 = "dried" + key21;
                        }

                        //Debug.Log(cellProperties.xCoord + ";" + cellProperties.yCoord);
                        riverProperties.riverTexture.GetComponent<SpriteRenderer>().sprite = getRiverSpriteByDirection(cellProperties.cellUp, key12, key21);
                        break;
                    }
            }

            //Debug.Log("Generated river: " + i);
            commentsText.text = "River part: "+i;

            if (i % 50 == 0)
                yield return null;
        }

        riversTexturesGenerated = true;
    }


    private Sprite getRiverSpriteByDirection(bool isUp, string name)
    {
        //Debug.Log(name);
        if (isUp)
        {
            return worldSettings.topRiversSprites[worldSettings.topRiversNames.IndexOf(name)];
        }
        else
        {
            return worldSettings.downRiversSprites[worldSettings.downRiversNames.IndexOf(name)];
        }
    }


    private Sprite getRiverSpriteByDirection(bool isUp, string name1, string name2)
    {
        try
        {
            //Debug.Log(name1);
            if (isUp)
            {
                return worldSettings.topRiversSprites[worldSettings.topRiversNames.IndexOf(name1)];
            }
            else
            {
                return worldSettings.downRiversSprites[worldSettings.downRiversNames.IndexOf(name1)];
            }
        }
        catch
        {
            //Debug.Log("Try: " + name2);
            if (isUp)
            {
                return worldSettings.topRiversSprites[worldSettings.topRiversNames.IndexOf(name2)];
            }
            else
            {
                return worldSettings.downRiversSprites[worldSettings.downRiversNames.IndexOf(name2)];
            }
        }
    }


    private string findRiverNeighbourLocation(int index, int addition, int riverNum, string key = "")
    {
        UniqueCellProperties cellProperties = riversLocations[index].GetComponent<UniqueCellProperties>();
        UniqueCellProperties neighbourCellProperties = riversLocations[index + addition].GetComponent<UniqueCellProperties>();
        UniqueRiverProperties neighbourRiverProperties = riversLocations[index + addition].GetComponent<UniqueRiverProperties>();

        //Debug.Log(neighbourCellProperties.xCoord + ";" + neighbourCellProperties.yCoord + ";;;" + cellProperties.xCoord + ";" + cellProperties.yCoord);
        if ((neighbourRiverProperties.riverNum == riverNum && (neighbourRiverProperties.type != "S" || addition == -1)) || neighbourRiverProperties.type == "E")
        {
            //Debug.Log("Passed!");
            if (cellProperties.xCoord - neighbourCellProperties.xCoord == 1)
            {
                return "Left";
            }
            else if (cellProperties.xCoord - neighbourCellProperties.xCoord == -1)
            {
                return "Right";
            }
            else
            {
                return "Vertical";
            }
        }
        else
        {
            //Debug.Log("Not Passed!");
            if (neighbourRiverProperties.riverNum == riverNum)
            {
                if (neighbourCellProperties.cellUp && neighbourCellProperties.yCoord == worldSettings.worldHeight - 1)
                    return "Vertical";
                else if (!neighbourCellProperties.cellUp && neighbourCellProperties.yCoord == 0)
                    return "Vertical";
                else if (neighbourCellProperties.xCoord == 0)
                    return "Left";
                else if (neighbourCellProperties.xCoord == worldSettings.worldWidth - 1)
                    return "Right";
                else
                    return findRiverNeighbourLocationByCoords(cellProperties.xCoord, cellProperties.yCoord, riverNum, cellProperties.cellUp, key);
            }
            else
                return findRiverNeighbourLocationByCoords(cellProperties.xCoord, cellProperties.yCoord, riverNum, cellProperties.cellUp, key);
        }
    }


    private string findRiverNeighbourLocationByCoords(int x, int y, int riverNum, bool cellUp, string key)
    {
        //Debug.Log("Neighbour by coords");
        if (x != 0)
        {
            if (CellProperties.drinkingWater.Contains(CellProperties.allCells[(x - 1) + ";" + y]))
            {
                UniqueRiverProperties riverProperties = CellProperties.allCells[(x - 1) + ";" + y].GetComponent<UniqueRiverProperties>();
                if (key != "Left" && (riverProperties.type == "A" || riverProperties.type == "C"))
                    return "Left";
            }
        }

        if (cellUp)
        {
            if (y != worldSettings.worldHeight - 1)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y + 1)]))
                {
                    UniqueRiverProperties riverProperties = CellProperties.allCells[x + ";" + (y + 1)].GetComponent<UniqueRiverProperties>();
                    if (key != "Vertical" && (riverProperties.type == "A" || riverProperties.type == "C"))
                        return "Vertical";
                }
            }
        }
        else
        {
            if (y != 0)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y - 1)]))
                {
                    UniqueRiverProperties riverProperties = CellProperties.allCells[x + ";" + (y - 1)].GetComponent<UniqueRiverProperties>();
                    if (key != "Vertical" && (riverProperties.type == "A" || riverProperties.type == "C"))
                        return "Vertical";
                }
            }
        }

        if (x != worldSettings.worldWidth - 1)
        {
            if (CellProperties.drinkingWater.Contains(CellProperties.allCells[(x + 1) + ";" + y]))
            {
                UniqueRiverProperties riverProperties = CellProperties.allCells[(x + 1) + ";" + y].GetComponent<UniqueRiverProperties>();
                if (key != "Right" && (riverProperties.type == "A" || riverProperties.type == "C"))
                    return "Right";
            }
        }



        if (x != 0)
        {
            if (CellProperties.drinkingWater.Contains(CellProperties.allCells[(x - 1) + ";" + y]))
            {
                if (key != "Left" && CellProperties.allCells[(x - 1) + ";" + y].GetComponent<UniqueRiverProperties>().riverNum == riverNum)
                    return "Left";
            }
        }

        if (cellUp)
        {
            if (y != worldSettings.worldHeight - 1)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y + 1)]))
                {
                    if (key != "Vertical" && CellProperties.allCells[x + ";" + (y + 1)].GetComponent<UniqueRiverProperties>().riverNum == riverNum)
                        return "Vertical";
                }
            }
        }
        else
        {
            if (y != 0)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y - 1)]))
                {
                    if (key != "Vertical" && CellProperties.allCells[x + ";" + (y - 1)].GetComponent<UniqueRiverProperties>().riverNum == riverNum)
                        return "Vertical";
                }
            }
        }

        return "Right";
    }


    private string findRiverNeighbourLocationByID(int x, int y, int prevId, bool cellUp)
    {
        //Debug.Log("Neighbour by id");

        if (x != 0)
        {
            if (CellProperties.drinkingWater.Contains(CellProperties.allCells[(x - 1) + ";" + y]))
            {
                if (CellProperties.allCells[(x - 1) + ";" + y].GetComponent<UniqueRiverProperties>().id == prevId)
                    return "Left";
            }
        }

        if (cellUp)
        {
            if (y != worldSettings.worldHeight - 1)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y + 1)]))
                {
                    if (CellProperties.allCells[x + ";" + (y + 1)].GetComponent<UniqueRiverProperties>().id == prevId)
                        return "Vertical";
                }
            }
        }
        else
        {
            if (y != 0)
            {
                if (CellProperties.drinkingWater.Contains(CellProperties.allCells[x + ";" + (y - 1)]))
                {
                    if (CellProperties.allCells[x + ";" + (y - 1)].GetComponent<UniqueRiverProperties>().id == prevId)
                        return "Vertical";
                }
            }
        }

        return "Right";
    }



    private IEnumerator changeSomeCellsWithRivers()
    {
        int counter = 0;
        System.Random rng = new System.Random(worldSettings.worldSeed);

        foreach (GameObject cell in CellProperties.drinkingWater)
        {
            UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();
            int chance;

            if (allLakesLocations.Contains(cell))
            {
                bool p = false;
                string cellType = getLandType(cellProperties.xCoord, cellProperties.yCoord, rng, ref p);
                cellProperties.cellType = cellType;
                cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, cellType);
                allLakesLocations.Remove(cell);
            }

            if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1f)
            {
                if (biomesMapValues[cellProperties.xCoord, cellProperties.yCoord] == 0f)
                {
                    switch (heightMapValues[cellProperties.xCoord, cellProperties.yCoord])
                    {
                        case 0f:
                            {
                                cellProperties.cellType = "desertGreen";
                                cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "desertGreen");
                                break;
                            }
                        case 0.33f:
                            {
                                chance = rng.Next(0, 2);
                                //Debug.Log("Got" + chance);
                                if (chance == 1)
                                {
                                    cellProperties.cellType = "desertGreen";
                                    cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "desertGreen");
                                }
                                else
                                {
                                    cellProperties.cellType = "hillyDesertGreen";
                                    cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "hillyDesertGreen");
                                }
                                break;
                            }
                        case 0.66f:
                            {
                                chance = rng.Next(0, 2);
                                if (chance == 1)
                                {
                                    cellProperties.cellType = "mountain";
                                    cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "mountain");

                                    if (CellProperties.passable.Contains(cell))
                                    {
                                        CellProperties.passable.Remove(cell);
                                        CellProperties.impassable.Add(cell);
                                    }
                                }
                                else
                                {
                                    cellProperties.cellType = "hillyDesertGreen";
                                    cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "hillyDesertGreen");

                                    if (CellProperties.impassable.Contains(cell))
                                    {
                                        CellProperties.impassable.Remove(cell);
                                        CellProperties.passable.Add(cell);
                                    }
                                }
                                break;
                            }
                        case 1f:
                            {
                                cellProperties.cellType = "mountain";
                                cell.GetComponent<SpriteRenderer>().sprite = getSpriteByDirection(cellProperties.cellUp, "mountain");
                                break;
                            }
                    }
                }
            }

            counter++;
            //Debug.Log("Checked: " + counter);
            commentsText.text = "Checked: "+counter;
            if (counter % 200 == 0)
                yield return null;
        }
        riversCellsChanged = true;
    }



    private IEnumerator getAllRequiredGroups()
    {
        commentsText.text = "Add all lakes cells to drinking water group";
        foreach (GameObject cell in allLakesLocations)
        {
            CellProperties.drinkingWater.Add(cell);
            UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();

            if (cellProperties.xCoord != worldSettings.worldWidth - 1)
            {
                if (!CellProperties.drinkingWater.Contains(CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord]) && !CellProperties.swimable.Contains(CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord]))
                    CellProperties.drinkingWater.Add(CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord]);
            }

            if (cellProperties.xCoord != 0)
            {
                if (!CellProperties.drinkingWater.Contains(CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord]) && !CellProperties.swimable.Contains(CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord]))
                    CellProperties.drinkingWater.Add(CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord]);
            }

            if (cellProperties.cellUp)
            {
                if (cellProperties.yCoord != worldSettings.worldHeight - 1)
                {
                    if (!CellProperties.drinkingWater.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)]) && !CellProperties.swimable.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)]))
                        CellProperties.drinkingWater.Add(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)]);
                }
            }
            else
            {
                if (cellProperties.yCoord != 0)
                {
                    if (!CellProperties.drinkingWater.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)]) && !CellProperties.swimable.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)]))
                        CellProperties.drinkingWater.Add(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)]);
                }
            }
        }

        yield return null;

        commentsText.text = "Remove all cells from drinking group if they are in swimable group";
        List<GameObject> cellsToRemove = new List<GameObject>();
        foreach (GameObject cell in CellProperties.drinkingWater)
        {
            if (CellProperties.swimable.Contains(cell))
                cellsToRemove.Add(cell);
        }

        yield return null;

        foreach (GameObject cell in cellsToRemove)
        {
            CellProperties.drinkingWater.Remove(cell);
        }

        yield return null;

        commentsText.text = "Get all shore cells";
        int counter = 0;
        foreach (GameObject cell in CellProperties.passable)
        {
            UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();

            if (nearTheWaterCell(cellProperties.xCoord, cellProperties.yCoord, cellProperties.cellUp))
            {
                CellProperties.shore.Add(cell);
            }

            counter++;

            if (counter % 300 == 0)
                yield return null;
        }

        yield return null;

        commentsText.text = "Remove from drinking water if cell is in the deserted temperature zone";
        counter = 0;
        cellsToRemove.Clear();
        foreach (GameObject cell in CellProperties.drinkingWater)
        {
            UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();

            if (temperatureMapValues[cellProperties.xCoord, cellProperties.yCoord] == 1.2f)
            {
                cellsToRemove.Add(cell);
            }

            counter++;

            if (counter % 300 == 0)
                yield return null;
        }

        counter = 0;
        foreach (GameObject cell in cellsToRemove)
        {
            if (CellProperties.drinkingWater.Contains(cell))
            {
                CellProperties.drinkingWater.Remove(cell);
            }

            counter++;

            if (counter % 300 == 0)
                yield return null;
        }

        Debug.Log("World generation done!");
    }
    


    private bool nearTheWaterCell(int x, int y, bool isUp)
    {
        if (x != 0)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[(x - 1)+";"+ y]))
                return true;
        }

        if (x > 1)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[(x - 2)+";"+ y]))
                return true;
        }

        if (x != worldSettings.worldWidth - 1)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[(x + 1)+";"+ y]))
                return true;
        }

        if (x < worldSettings.worldWidth - 2)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[(x + 2)+";"+ y]))
                return true;
        }

        if (y != worldSettings.worldHeight - 1)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[x+";"+ (y+1)]))
                return true;

            if (x != 0)
            {
                if (CellProperties.swimable.Contains(CellProperties.allCells[(x-1)+";"+ (y+1)]))
                    return true;
            }
            
            if (x != worldSettings.worldWidth - 1)
            {
                if (CellProperties.swimable.Contains(CellProperties.allCells[(x+1)+";"+ (y+1)]))
                    return true;
            }
        }

        if (y != 0)
        {
            if (CellProperties.swimable.Contains(CellProperties.allCells[x+";"+ (y-1)]))
                return true;

            if (x != 0)
            {
                if (CellProperties.swimable.Contains(CellProperties.allCells[(x-1)+";"+ (y-1)]))
                    return true;
            }
            
            if (x != worldSettings.worldWidth - 1)
            {
                if (CellProperties.swimable.Contains(CellProperties.allCells[(x+1)+";"+ (y-1)]))
                    return true;
            }
        }

        if (isUp)
        {
            if (y != worldSettings.worldHeight - 1)
            {
                if (x > 1)
                {
                    if (CellProperties.swimable.Contains(CellProperties.allCells[(x-2)+";"+ (y+1)]))
                        return true;
                }
                
                if (x < worldSettings.worldWidth - 2)
                {
                    if (CellProperties.swimable.Contains(CellProperties.allCells[(x+2)+";"+ (y+1)]))
                        return true;
                }
            }
        }
        else
        {
            if (y != 0)
            {
                if (x > 1)
                {
                    if (CellProperties.swimable.Contains(CellProperties.allCells[(x-2)+";"+ (y-1)]))
                        return true;
                }
                
                if (x < worldSettings.worldWidth - 2)
                {
                    if (CellProperties.swimable.Contains(CellProperties.allCells[(x+2)+";"+ (y-1)]))
                        return true;
                }
            }
        }

        return false;
    }
}
