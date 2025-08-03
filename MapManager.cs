using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;

public class MapManager : MonoBehaviour
{
    [SerializeField]
    private GameObject civilizationAI;
    [SerializeField]
    private TMP_InputField tmpInputField, groupName;
    [SerializeField]
    private TMP_Text listOfGroups;
    [SerializeField]
    private OutlineManager outlineManager;

    private List<string> colorsLeftOne, colorsLeftTwo;


    public GameObject createCell(GameObject prefabUp, GameObject prefabDown, int x, int y, float z, bool isUp)
    {
        GameObject newCell;

        if (isUp)
        {
            newCell = Instantiate(prefabUp, new Vector3(x * GameConstants.xOffset, y * GameConstants.yOffset, z), Quaternion.identity);
        }
        else
        {
            newCell = Instantiate(prefabDown, new Vector3(x * GameConstants.xOffset, (y * GameConstants.yOffset) + GameConstants.yOffsetAdd, z), Quaternion.identity);
        }

        return newCell;
    }


    public GameObject createInTheCell(GameObject prefab, int x, int y, float z)
    {
        return Instantiate(prefab, new Vector3(x * GameConstants.xOffset, y * GameConstants.yOffset, z), Quaternion.identity);
    }


    public void createNewGroup()
    {
        if (colorsLeftOne == null)
        {
            colorsLeftOne = new List<string>(GameConstants.colorPull);
            colorsLeftTwo = new List<string>(GameConstants.colorPull);
        }
        else if (colorsLeftOne.Count == 0)
        {
            colorsLeftOne = new List<string>(GameConstants.colorPull);
            colorsLeftTwo = new List<string>(GameConstants.colorPull);
        }

        GameObject newCiv = Instantiate(civilizationAI, new Vector3(0,0,0), Quaternion.identity);
        CivilizationProperties properties = newCiv.GetComponent<CivilizationProperties>();
        properties.civName = tmpInputField.text;
        properties.territory = new HashSet<GameObject>();

        Color color1, color2;
        int colorNum = UnityEngine.Random.Range(0, colorsLeftOne.Count);
        ColorUtility.TryParseHtmlString(colorsLeftOne[colorNum], out color1);
        colorsLeftOne.RemoveAt(colorNum);
        colorNum = UnityEngine.Random.Range(0, colorsLeftTwo.Count);
        ColorUtility.TryParseHtmlString(colorsLeftTwo[colorNum], out color2);
        colorsLeftTwo.RemoveAt(colorNum);

        properties.civPrimaryColor = color1;
        properties.civSecondaryColor = color2;

        CellProperties.civilizations.Add(tmpInputField.text, newCiv);
        CellProperties.borders.Add(tmpInputField.text, new Dictionary<string, GameObject>());
        //Debug.Log("Created!");

        string list = "";
        foreach (string key in CellProperties.borders.Keys)
        {
            if (list == "")
                list = key;
            else
                list = list + ", " + key;
        }
        listOfGroups.text = list;
    }


    public void addCellToGroup(GameObject cell)
    {
        if (CellProperties.civilizations.ContainsKey(groupName.text) && cell != null)
        {
            CivilizationProperties properties = CellProperties.civilizations[groupName.text].GetComponent<CivilizationProperties>();

            if (!properties.territory.Contains(cell))
            {
                if (!CellProperties.occupiedCells.Contains(cell))
                {
                    properties.territory.Add(cell);
                    CellProperties.occupiedCells.Add(cell);
                    //Debug.Log(groupName.text);
                    outlineManager.updateOutlineAdded(groupName.text, cell);
                    cell.GetComponent<UniqueCellProperties>().occupiedBy = groupName.text;
                    Debug.Log("Added!");
                }
                else
                {
                    CivilizationProperties propertiesOther = CellProperties.civilizations[cell.GetComponent<UniqueCellProperties>().occupiedBy].GetComponent<CivilizationProperties>();
                    propertiesOther.territory.Remove(cell);
                    outlineManager.updateOutlineRemoved(cell.GetComponent<UniqueCellProperties>().occupiedBy, cell);

                    properties.territory.Add(cell);
                    outlineManager.updateOutlineAdded(groupName.text, cell);
                    cell.GetComponent<UniqueCellProperties>().occupiedBy = groupName.text;
                    Debug.Log("Changed!");
                }
            }
            else
                Debug.Log("Already there!");
        }
        else
            Debug.Log("This group does not exists!");
    }
    

    public void removeCellFromGroup(GameObject cell)
    {
        if (CellProperties.civilizations.ContainsKey(groupName.text) && cell!=null)
        {
            CivilizationProperties properties = CellProperties.civilizations[groupName.text].GetComponent<CivilizationProperties>();

            if (properties.territory.Contains(cell))
            {
                properties.territory.Remove(cell);
                CellProperties.occupiedCells.Remove(cell);
                //Debug.Log(groupName.text);
                outlineManager.updateOutlineRemoved(groupName.text, cell);
                cell.GetComponent<UniqueCellProperties>().occupiedBy = "";
                Debug.Log("Removed!");
            }
            else
                Debug.Log("It is not there!");
        }
        else
            Debug.Log("This group does not exists!");
    }
}
