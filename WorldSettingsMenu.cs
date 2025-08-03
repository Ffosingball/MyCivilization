using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;

public class WorldSettingsMenu : MonoBehaviour
{
    public VariableInput worldHeight, worldWidth;
    public VariableInput waterMapScale, waterMapExponent, waterDeepLevel, waterShallowLevel, secondaryNoiseMultiplier, lakesMultiplier, lakesExponent;
    public VariableInput temperatureMapScale, temperatureRandomnessDivider, coldLevel, warmLevel, hotLevel, temperatureMapExponent, desertLevel;
    public VariableInput heightMapScale, heightMountainsLevel, heightMountainsOrHillsLevel, heightHillsLevel, heightMapExponent;
    public VariableInput biomesMapScale, biomesForestLevel, biomesMiddleLevel, biomesMapExponent;
    public VariableInput islandChance, otherThingsChance, lakesChance, rareCellsChance, hillsChance;
    public VariableInput riverAppearChance;
    public VariableInput distanceBetweenRiversStarts, minNewLakeSize, maxNewLakeSize;
    public WorldSettings worldSettings;
    public GameObject advancedSettingsPanel, simpleSettingsPanel, worldSettingsPanel;
    public TMP_Dropdown worldSizeDropdown, worldTemperatureDropdown, biomesSizeDropdown, amountOfRiversDropdown, worldHillinessDropdown, worldTypeDropdown, waterLevelDropdown;


    private List<VariableInput> allInputsList;
    private bool advancedWindowIsOn = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is create
    private void Awake()
    {
        worldSettings.worldSeed = 0;
        ResetWorldSettingsToDefault();
        allInputsList = new List<VariableInput>();

        // Connect input fields to variables
        worldHeight.Initialize(
            () => worldSettings.worldHeight.ToString(),
            (val) => worldSettings.worldHeight = int.Parse(val)
        );
        allInputsList.Add(worldHeight);

        worldWidth.Initialize(
            () => worldSettings.worldWidth.ToString(),
            (val) => worldSettings.worldWidth = int.Parse(val)
        );
        allInputsList.Add(worldWidth);

        lakesExponent.Initialize(
            () => worldSettings.lakesExponent.ToString(),
            (val) => worldSettings.lakesExponent = float.Parse(val)
        );
        allInputsList.Add(lakesExponent);//-----------------------

        lakesMultiplier.Initialize(
            () => worldSettings.lakesMultiplier.ToString(),
            (val) => worldSettings.lakesMultiplier = float.Parse(val)
        );
        allInputsList.Add(lakesMultiplier);

        waterMapScale.Initialize(
            () => worldSettings.waterMapScale.ToString(),
            (val) => worldSettings.waterMapScale = float.Parse(val)
        );
        allInputsList.Add(waterMapScale);

        waterMapExponent.Initialize(
            () => worldSettings.waterMapExponent.ToString(),
            (val) => worldSettings.waterMapExponent = float.Parse(val)
        );
        allInputsList.Add(waterMapExponent);

        waterDeepLevel.Initialize(
            () => worldSettings.waterDeepLevel.ToString(),
            (val) => worldSettings.waterDeepLevel = float.Parse(val)
        );
        allInputsList.Add(waterDeepLevel);

        waterShallowLevel.Initialize(
            () => worldSettings.waterShallowLevel.ToString(),
            (val) => worldSettings.waterShallowLevel = float.Parse(val)
        );
        allInputsList.Add(waterShallowLevel);

        secondaryNoiseMultiplier.Initialize(
            () => worldSettings.secondaryNoiseMultiplier.ToString(),
            (val) => worldSettings.secondaryNoiseMultiplier = float.Parse(val)
        );
        allInputsList.Add(secondaryNoiseMultiplier);

        temperatureMapScale.Initialize(
            () => worldSettings.temperatureMapScale.ToString(),
            (val) => worldSettings.temperatureMapScale = float.Parse(val)
        );
        allInputsList.Add(temperatureMapScale);

        temperatureRandomnessDivider.Initialize(
            () => worldSettings.temperatureRandomnessDivider.ToString(),
            (val) => worldSettings.temperatureRandomnessDivider = float.Parse(val)
        );
        allInputsList.Add(temperatureRandomnessDivider);

        coldLevel.Initialize(
            () => worldSettings.coldLevel.ToString(),
            (val) => worldSettings.coldLevel = float.Parse(val)
        );
        allInputsList.Add(coldLevel);

        warmLevel.Initialize(
            () => worldSettings.warmLevel.ToString(),
            (val) => worldSettings.warmLevel = float.Parse(val)
        );
        allInputsList.Add(warmLevel);

        hotLevel.Initialize(
            () => worldSettings.hotLevel.ToString(),
            (val) => worldSettings.hotLevel = float.Parse(val)
        );
        allInputsList.Add(hotLevel);

        desertLevel.Initialize(
            () => worldSettings.desertLevel.ToString(),
            (val) => worldSettings.desertLevel = float.Parse(val)
        );
        allInputsList.Add(desertLevel);

        temperatureMapExponent.Initialize(
            () => worldSettings.temperatureMapExponent.ToString(),
            (val) => worldSettings.temperatureMapExponent = float.Parse(val)
        );
        allInputsList.Add(temperatureMapExponent);

        heightMapScale.Initialize(
            () => worldSettings.heightMapScale.ToString(),
            (val) => worldSettings.heightMapScale = float.Parse(val)
        );
        allInputsList.Add(heightMapScale);

        heightMountainsLevel.Initialize(
            () => worldSettings.heightMountainsLevel.ToString(),
            (val) => worldSettings.heightMountainsLevel = float.Parse(val)
        );
        allInputsList.Add(heightMountainsLevel);

        heightMountainsOrHillsLevel.Initialize(
            () => worldSettings.heightMountainsOrHillsLevel.ToString(),
            (val) => worldSettings.heightMountainsOrHillsLevel = float.Parse(val)
        );
        allInputsList.Add(heightMountainsOrHillsLevel);

        heightHillsLevel.Initialize(
            () => worldSettings.heightHillsLevel.ToString(),
            (val) => worldSettings.heightHillsLevel = float.Parse(val)
        );
        allInputsList.Add(heightHillsLevel);

        biomesMapScale.Initialize(
            () => worldSettings.biomesMapScale.ToString(),
            (val) => worldSettings.biomesMapScale = float.Parse(val)
        );
        allInputsList.Add(biomesMapScale);

        heightMapExponent.Initialize(
            () => worldSettings.heightMapExponent.ToString(),
            (val) => worldSettings.heightMapExponent = float.Parse(val)
        );
        allInputsList.Add(heightMapExponent);

        biomesForestLevel.Initialize(
            () => worldSettings.biomesForestLevel.ToString(),
            (val) => worldSettings.biomesForestLevel = float.Parse(val)
        );
        allInputsList.Add(biomesForestLevel);

        biomesMiddleLevel.Initialize(
            () => worldSettings.biomesMiddleLevel.ToString(),
            (val) => worldSettings.biomesMiddleLevel = float.Parse(val)
        );
        allInputsList.Add(biomesMiddleLevel);

        biomesMapExponent.Initialize(
            () => worldSettings.biomesMapExponent.ToString(),
            (val) => worldSettings.biomesMapExponent = float.Parse(val)
        );
        allInputsList.Add(biomesMapExponent);

        islandChance.Initialize(
            () => worldSettings.islandChance.ToString(),
            (val) => worldSettings.islandChance = float.Parse(val)
        );
        allInputsList.Add(islandChance);

        otherThingsChance.Initialize(
            () => worldSettings.otherThingsChance.ToString(),
            (val) => worldSettings.otherThingsChance = float.Parse(val)
        );
        allInputsList.Add(otherThingsChance);

        lakesChance.Initialize(
            () => worldSettings.lakesChance.ToString(),
            (val) => worldSettings.lakesChance = float.Parse(val)
        );
        allInputsList.Add(lakesChance);

        rareCellsChance.Initialize(
            () => worldSettings.rareCellsChance.ToString(),
            (val) => worldSettings.rareCellsChance = float.Parse(val)
        );
        allInputsList.Add(rareCellsChance);

        hillsChance.Initialize(
            () => worldSettings.hillsChance.ToString(),
            (val) => worldSettings.hillsChance = float.Parse(val)
        );
        allInputsList.Add(hillsChance);

        riverAppearChance.Initialize(
            () => worldSettings.riverAppearChance.ToString(),
            (val) => worldSettings.riverAppearChance = float.Parse(val)
        );
        allInputsList.Add(riverAppearChance);

        distanceBetweenRiversStarts.Initialize(
            () => worldSettings.distanceBetweenRiversStarts.ToString(),
            (val) => worldSettings.distanceBetweenRiversStarts = int.Parse(val)
        );
        allInputsList.Add(distanceBetweenRiversStarts);

        minNewLakeSize.Initialize(
            () => worldSettings.minNewLakeSize.ToString(),
            (val) => worldSettings.minNewLakeSize = int.Parse(val)
        );
        allInputsList.Add(minNewLakeSize);

        maxNewLakeSize.Initialize(
            () => worldSettings.maxNewLakeSize.ToString(),
            (val) => worldSettings.maxNewLakeSize = int.Parse(val)
        );
        allInputsList.Add(maxNewLakeSize);

        StartCoroutine(updateInputValues());
    }


    private IEnumerator updateInputValues()
    {
        while (true)
        {
            if (!advancedWindowIsOn)
            {
                foreach (VariableInput varInput in allInputsList)
                {
                    varInput.OnVariableUpdate();
                }
            }

            yield return new WaitForSeconds(1f);
        }
    }


    private void Start()
    {
        worldSettingsPanel.SetActive(true);
        simpleSettingsPanel.SetActive(true);
        advancedSettingsPanel.SetActive(false);
        advancedWindowIsOn = false;
    }


    public void setAdvancedPanel()
    {
        simpleSettingsPanel.SetActive(false);
        advancedSettingsPanel.SetActive(true);
        advancedWindowIsOn = true;
    }


    public void setSimplePanel()
    {
        simpleSettingsPanel.SetActive(true);
        advancedSettingsPanel.SetActive(false);
        advancedWindowIsOn = false; 
    }


    public void turnOnWorldSettingsPanel()
    {
        worldSettingsPanel.SetActive(true);
    }


    public void turnOffWorldSettingsPanel()
    {
        worldSettingsPanel.SetActive(false);
    }


    public void onWorldSizeChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.worldHeight = 20;
                worldSettings.worldWidth = 40;
                break;
            case 1:
                worldSettings.worldHeight = 40;
                worldSettings.worldWidth = 80;
                break;
            case 2:
                worldSettings.worldHeight = 60;
                worldSettings.worldWidth = 120;
                break;
            case 3:
                worldSettings.worldHeight = 80;
                worldSettings.worldWidth = 160;
                break;
            case 4:
                worldSettings.worldHeight = 100;
                worldSettings.worldWidth = 200;
                break;
            case 5:
                break;
        }
    }


    public void onTemperatureChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.coldLevel = 0.55f;
                worldSettings.warmLevel = 0.9f;
                worldSettings.hotLevel = 1.1f;
                worldSettings.desertLevel = 1.1f;
                break;
            case 1:
                worldSettings.coldLevel = 0.25f;
                worldSettings.warmLevel = 0.65f;
                worldSettings.hotLevel = 1.1f;
                worldSettings.desertLevel = 1.1f;
                break;
            case 2:
                worldSettings.coldLevel = 0.15f;
                worldSettings.warmLevel = 0.5f;
                worldSettings.hotLevel = 0.75f;
                worldSettings.desertLevel = 1.1f;
                break;
            case 3:
                worldSettings.coldLevel = -0.1f;
                worldSettings.warmLevel = 0.35f;
                worldSettings.hotLevel = 0.6f;
                worldSettings.desertLevel = 0.9f;
                break;
            case 4:
                worldSettings.coldLevel = -0.1f;
                worldSettings.warmLevel = 0.05f;
                worldSettings.hotLevel = 0.4f;
                worldSettings.desertLevel = 0.7f;
                break;
            case 5:
                break;
        }
    }


    public void onBiomesSizeChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.biomesMapScale = 30;
                break;
            case 1:
                worldSettings.biomesMapScale = 14;
                break;
            case 2:
                worldSettings.biomesMapScale = 6;
                break;
            case 3:
                break;
        }
    }


    public void onRiversAmountChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.riverAppearChance = 0.45f;
                worldSettings.distanceBetweenRiversStarts = 8;
                break;
            case 1:
                worldSettings.riverAppearChance = 0.65f;
                worldSettings.distanceBetweenRiversStarts = 6;
                break;
            case 2:
                worldSettings.riverAppearChance = 0.95f;
                worldSettings.distanceBetweenRiversStarts = 4;
                break;
            case 3:
                break;
        }
    }


    public void onWorldHillinessChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.heightMountainsLevel = 1.1f;
                worldSettings.heightMountainsOrHillsLevel = 1.1f;
                worldSettings.heightHillsLevel = 1.1f;
                break;
            case 1:
                worldSettings.heightMountainsLevel = 0.8f;
                worldSettings.heightMountainsOrHillsLevel = 0.65f;
                worldSettings.heightHillsLevel = 0.5f;
                break;
            case 2:
                worldSettings.heightMountainsLevel = 0.75f;
                worldSettings.heightMountainsOrHillsLevel = 0.5f;
                worldSettings.heightHillsLevel = 0.35f;
                break;
            case 3:
                worldSettings.heightMountainsLevel = 0.6f;
                worldSettings.heightMountainsOrHillsLevel = 0.3f;
                worldSettings.heightHillsLevel = 0.2f;
                break;
            case 4:
                worldSettings.heightMountainsLevel = 0.5f;
                worldSettings.heightMountainsOrHillsLevel = 0.14f;
                worldSettings.heightHillsLevel = 0.05f;
                break;
            case 5:
                break;
        }
    }


    public void onWorldTypeChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.waterMapScale = 2;
                break;
            case 1:
                worldSettings.waterMapScale = 4;
                break;
            case 2:
                worldSettings.waterMapScale = 8;
                break;
            case 3:
                worldSettings.waterMapScale = 13;
                break;
            case 4:
                worldSettings.waterMapScale = 20;
                break;
            case 5:
                break;
        }
    }


    public void onWaterLevelChange(int choice)
    {
        switch (choice)
        {
            case 0:
                worldSettings.waterDeepLevel = 0.36f;
                worldSettings.waterShallowLevel = 0.4f;
                break;
            case 1:
                worldSettings.waterDeepLevel = 0.46f;
                worldSettings.waterShallowLevel = 0.5f;
                break;
            case 2:
                worldSettings.waterDeepLevel = 0.56f;
                worldSettings.waterShallowLevel = 0.6f;
                break;
            case 3:
                break;
        }
    }




    public void worldSizeVariableChanged()
    {
        worldSizeDropdown.value = 5;
    }


    public void temperatureVariableChange()
    {
        worldTemperatureDropdown.value = 5;
    }


    public void biomesSizeVariableChange()
    {
        biomesSizeDropdown.value = 3;
    }


    public void riversAmountVariableChange()
    {
        amountOfRiversDropdown.value = 3;
    }


    public void worldHillinessVariableChange()
    {
        worldHillinessDropdown.value = 5;
    }


    public void worldTypeVariableChange()
    {
        worldTypeDropdown.value = 5;
    }


    public void waterLevelVariableChange()
    {
        waterLevelDropdown.value = 3;
    }



    public void ResetWorldSettingsToDefault()
    {
        worldSizeDropdown.value = 2;
        worldTemperatureDropdown.value = 2;
        biomesSizeDropdown.value = 1;
        amountOfRiversDropdown.value = 1;
        worldHillinessDropdown.value = 2;
        worldTypeDropdown.value = 0;
        waterLevelDropdown.value = 1;

        worldSettings.waterMapExponent = 1f;
        worldSettings.secondaryNoiseMultiplier = 2.5f;
        worldSettings.lakesMultiplier = 4f;
        worldSettings.lakesExponent = 0.5f;
        worldSettings.temperatureRandomnessDivider = 3f;
        worldSettings.temperatureMapExponent = 1f;
        worldSettings.useSecondaryNoiseWater = false;
        worldSettings.heightMapScale = 8f;
        worldSettings.heightMapExponent = 2f;
        worldSettings.biomesForestLevel = 0.6f;
        worldSettings.biomesMiddleLevel = 0.4f;
        worldSettings.biomesMapExponent = 1f;
        worldSettings.islandChance = 0.01f;
        worldSettings.otherThingsChance = 0.5f;
        worldSettings.lakesChance = 0.03f;
        worldSettings.rareCellsChance = 0.05f;
        worldSettings.hillsChance = 0.1f;
        worldSettings.minNewLakeSize = 5;
        worldSettings.maxNewLakeSize = 10;

        worldSettings.worldHeight = 60;
        worldSettings.worldWidth = 120;
        worldSettings.coldLevel = 0.15f;
        worldSettings.warmLevel = 0.5f;
        worldSettings.hotLevel = 0.75f;
        worldSettings.desertLevel = 1.1f;
        worldSettings.biomesMapScale = 14;
        worldSettings.riverAppearChance = 0.65f;
        worldSettings.distanceBetweenRiversStarts = 6;
        worldSettings.heightMountainsLevel = 0.75f;
        worldSettings.heightMountainsOrHillsLevel = 0.5f;
        worldSettings.heightHillsLevel = 0.35f;
        worldSettings.waterMapScale = 2;
        worldSettings.waterShallowLevel = 0.5f;
        worldSettings.waterDeepLevel = 0.46f;
    }
}
