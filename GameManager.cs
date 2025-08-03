using System;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private MapManager mapManager;
    [SerializeField]
    private WorldGenerator worldGenerator;
    [SerializeField]
    private MapFilterManager mapFilterManager;
    [SerializeField]
    private WorldSettings worldSettings;
    [SerializeField]
    private TMP_Text seedText;

    private bool addToGroupCell = false;
    [HideInInspector]
    public Action<GameObject> leftMouseClick, rightMouseClick;
    [HideInInspector]
    public GameObject objectHoveredByMouse = null;
    [HideInInspector]
    public Vector2 mousePosition;
    [HideInInspector]
    public bool showMaps = false, showRiverPlaces = false;

    public void generateWorld()
    {
        StartCoroutine(worldGenerator.generateRandomWorld());
    }


    public void generateWorldBySettings()
    {
        StartCoroutine(worldGenerator.GenerateWorld());
    }


    public void generateWorldSeed()
    {
        worldGenerator.generateWorldSeed();
        seedText.text = worldSettings.worldSeed.ToString();
    }


    public void getWorldSeedFromInput()
    {
        worldGenerator.getWorldSeedFromInput();
        seedText.text = worldSettings.worldSeed.ToString();
    }


    public void getWorldSeedFromInput2()
    {
        worldGenerator.getWorldSeedFromInput2();
        seedText.text = worldSettings.worldSeed.ToString();
    }


    private void Update()
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
        GameObject hoveredObject;

        if (hit.collider != null)
        {
            hoveredObject = hit.collider.gameObject;

            if (hoveredObject.GetComponent<UniqueCellProperties>() != null)
            {
                if (objectHoveredByMouse != hoveredObject)
                {
                    objectHoveredByMouse = hoveredObject;
                    mapFilterManager.showSelectedCell(hoveredObject);
                }
            }
        }
    }


    public void createNewGroup()
    {
        mapManager.createNewGroup();
    }


    public void addToGroupToggle()
    {
        addToGroupCell = !addToGroupCell;

        if (addToGroupCell)
        {
            leftMouseClick = AddToGroupCell;
            rightMouseClick = RemoveFromGroupCell;
        }
        else
        {
            leftMouseClick = null;
            rightMouseClick = null;
        }

        //Debug.Log("Toggled! " + addToGroupCell);
    }


    public void showMapsToggle()
    {
        showMaps = !showMaps;
    }


    public void showRiverPlacesToggle()
    {
        showRiverPlaces = !showRiverPlaces;
    }


    public void useSecondaryNoiseToggle()
    {
        worldSettings.useSecondaryNoiseWater = !worldSettings.useSecondaryNoiseWater;
    }


    private void AddToGroupCell(GameObject cell)
    {
        mapManager.addCellToGroup(cell);
    }


    private void RemoveFromGroupCell(GameObject cell)
    {
        mapManager.removeCellFromGroup(cell);
    }
    

    public void ExitGame()
    {
        Application.Quit();
    }
}
