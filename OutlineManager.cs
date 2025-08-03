using UnityEngine;

public class OutlineManager : MonoBehaviour
{
    [SerializeField]
    private WorldSettings worldSettings;
    [SerializeField]
    private MapManager mapManager;
    [SerializeField]
    private GameObject border;

    //KEY FOR BORDERS LEFT FIRST THEN RIGHT; BOTTOM FIRST THEN TOP
    public void updateOutlineAdded(string name, GameObject cell)
    {
        UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();
        CivilizationProperties civProperties = CellProperties.civilizations[name].GetComponent<CivilizationProperties>();

        //Left side
        if (cellProperties.xCoord != 0)
        {
            UniqueCellProperties leftCell = CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord].GetComponent<UniqueCellProperties>();
            //Debug.Log("Key: "+(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord);

            if (civProperties.territory.Contains(CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord]))
            {
                //Debug.Log(leftCell.id);
                Destroy(CellProperties.borders[name][leftCell.id + ";" + cellProperties.id]);
                CellProperties.borders[name].Remove(leftCell.id + ";" + cellProperties.id);
            }
            else
            {
                if (cellProperties.cellUp)
                    createOutline(300, cellProperties.xCoord, cellProperties.yCoord, leftCell.id + ";" + cellProperties.id, civProperties);
                else
                    createOutline(240, cellProperties.xCoord, cellProperties.yCoord, leftCell.id + ";" + cellProperties.id, civProperties);
            }
        }
        else
        {
            if (cellProperties.cellUp)
                createOutline(300, cellProperties.xCoord, cellProperties.yCoord, "-1;" + cellProperties.id, civProperties);
            else
                createOutline(240, cellProperties.xCoord, cellProperties.yCoord, "-1;" + cellProperties.id, civProperties);
        }

        //Right side
        if (cellProperties.xCoord != worldSettings.worldWidth - 1)
        {
            UniqueCellProperties rightCell = CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord].GetComponent<UniqueCellProperties>();
            //Debug.Log("Key: "+(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord);

            if (civProperties.territory.Contains(CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord]))
            {
                //Debug.Log(leftCell.id);
                Destroy(CellProperties.borders[name][cellProperties.id + ";" + rightCell.id]);
                CellProperties.borders[name].Remove(cellProperties.id + ";" + rightCell.id);
            }
            else
            {
                if (cellProperties.cellUp)
                    createOutline(60, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";" + rightCell.id, civProperties);
                else
                    createOutline(120, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";" + rightCell.id, civProperties);
            }
        }
        else
        {
            if (cellProperties.cellUp)
                createOutline(60, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";-1", civProperties);
            else
                createOutline(120, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";-1", civProperties);
        }

        //Up or down
        if (cellProperties.cellUp)
        {
            if (cellProperties.yCoord != worldSettings.worldHeight - 1)
            {
                UniqueCellProperties upCell = CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)].GetComponent<UniqueCellProperties>();
                //Debug.Log("Key: "+cellProperties.id + ";" + upCell.id);

                if (civProperties.territory.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)]))
                {
                    //Debug.Log(leftCell.id);
                    Destroy(CellProperties.borders[name][cellProperties.id + ";" + upCell.id]);
                    CellProperties.borders[name].Remove(cellProperties.id + ";" + upCell.id);
                }
                else
                    createOutline(180, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";" + upCell.id, civProperties);
            }
            else
                createOutline(180, cellProperties.xCoord, cellProperties.yCoord, cellProperties.id + ";-1", civProperties);
        }
        else
        {
            if (cellProperties.yCoord != 0)
            {
                UniqueCellProperties botCell = CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)].GetComponent<UniqueCellProperties>();
                //Debug.Log("Key: "+botCell.id + ";" + cellProperties.id);

                if (civProperties.territory.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)]))
                {
                    //Debug.Log(leftCell.id);
                    Destroy(CellProperties.borders[name][botCell.id + ";" + cellProperties.id]);
                    CellProperties.borders[name].Remove(botCell.id + ";" + cellProperties.id);
                }
                else
                    createOutline(0, cellProperties.xCoord, cellProperties.yCoord, botCell.id + ";" + cellProperties.id, civProperties);
            }
            else
                createOutline(0, cellProperties.xCoord, cellProperties.yCoord, "-1;" + cellProperties.id, civProperties);
        }
    }


    public void updateOutlineRemoved(string name, GameObject cell)
    { 
        UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();
        CivilizationProperties civProperties = CellProperties.civilizations[name].GetComponent<CivilizationProperties>();

        //Left side
        if (cellProperties.xCoord != 0)
        {
            UniqueCellProperties leftCell = CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord].GetComponent<UniqueCellProperties>();
            //Debug.Log("Key: "+(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord);

            if (civProperties.territory.Contains(CellProperties.allCells[(cellProperties.xCoord - 1) + ";" + cellProperties.yCoord]))
            {
                //Debug.Log(leftCell.id);
                if (leftCell.cellUp)
                    createOutline(60, leftCell.xCoord, leftCell.yCoord, leftCell.id + ";" + cellProperties.id, civProperties);
                else
                    createOutline(120, leftCell.xCoord, leftCell.yCoord, leftCell.id + ";" + cellProperties.id, civProperties);
            }
            else
            {
                Destroy(CellProperties.borders[name][leftCell.id + ";" + cellProperties.id]);
                CellProperties.borders[name].Remove(leftCell.id + ";" + cellProperties.id);
            }
        }
        else
        {
            Destroy(CellProperties.borders[name]["-1;" + cellProperties.id]);
            CellProperties.borders[name].Remove("-1;" + cellProperties.id);
        }

        //Right side
        if (cellProperties.xCoord != worldSettings.worldWidth - 1)
        {
            UniqueCellProperties rightCell = CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord].GetComponent<UniqueCellProperties>();
            //Debug.Log("Key: "+(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord);

            if (civProperties.territory.Contains(CellProperties.allCells[(cellProperties.xCoord + 1) + ";" + cellProperties.yCoord]))
            {
                //Debug.Log(leftCell.id);
                if (rightCell.cellUp)
                    createOutline(300, rightCell.xCoord, rightCell.yCoord, cellProperties.id + ";" + rightCell.id, civProperties);
                else
                    createOutline(240, rightCell.xCoord, rightCell.yCoord, cellProperties.id + ";" + rightCell.id, civProperties);
            }
            else
            {
                Destroy(CellProperties.borders[name][cellProperties.id + ";" + rightCell.id]);
                CellProperties.borders[name].Remove(cellProperties.id + ";" + rightCell.id);
            }
        }
        else
        {
            Destroy(CellProperties.borders[name][cellProperties.id + ";-1"]);
            CellProperties.borders[name].Remove(cellProperties.id + ";-1");
        }

        //Up or down
        if (cellProperties.cellUp)
        {
            if (cellProperties.yCoord != worldSettings.worldHeight - 1)
            {
                UniqueCellProperties upCell = CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)].GetComponent<UniqueCellProperties>();
                //Debug.Log("Key: "+cellProperties.id + ";" + upCell.id);

                if (civProperties.territory.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord + 1)]))
                {
                    //Debug.Log(leftCell.id);
                    createOutline(0,  upCell.xCoord, upCell.yCoord, cellProperties.id + ";" + upCell.id, civProperties);
                }
                else
                { 
                    Destroy(CellProperties.borders[name][cellProperties.id + ";" + upCell.id]);
                    CellProperties.borders[name].Remove(cellProperties.id + ";" + upCell.id);
                }
            }
            else
            { 
                Destroy(CellProperties.borders[name][cellProperties.id + ";-1"]);
                CellProperties.borders[name].Remove(cellProperties.id + ";-1");
            }
        }
        else
        {
            if (cellProperties.yCoord != 0)
            {
                UniqueCellProperties botCell = CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)].GetComponent<UniqueCellProperties>();
                //Debug.Log("Key: "+botCell.id + ";" + cellProperties.id);

                if (civProperties.territory.Contains(CellProperties.allCells[cellProperties.xCoord + ";" + (cellProperties.yCoord - 1)]))
                {
                    //Debug.Log(leftCell.id);
                    createOutline(180, botCell.xCoord, botCell.yCoord, botCell.id + ";" + cellProperties.id, civProperties);
                }
                else
                { 
                    Destroy(CellProperties.borders[name][botCell.id + ";" + cellProperties.id]);
                    CellProperties.borders[name].Remove(botCell.id + ";" + cellProperties.id);
                }
            }
            else
            { 
                Destroy(CellProperties.borders[name]["-1;" + cellProperties.id]);
                CellProperties.borders[name].Remove("-1;" + cellProperties.id);
            }
        }
    }


    public void createOutline(int rotation, int x, int y, string key, CivilizationProperties civProperties)
    {
        //Debug.Log(rotation + "; " + key);
        GameObject newBorder = mapManager.createInTheCell(border, x, y, (worldSettings.worldHeight * worldSettings.worldWidth * -0.001f) - 2);

        Transform borderTrans = newBorder.GetComponent<Transform>();
        borderTrans.position = new Vector3(borderTrans.position.x + GameConstants.xBordersOffset[rotation], borderTrans.position.y + GameConstants.yBordersOffset[rotation], borderTrans.position.z);
        borderTrans.rotation = Quaternion.Euler(0, 0, rotation);

        Transform child = newBorder.transform.GetChild(0); // Gets the first child
        GameObject borderColor = child.gameObject;
        borderColor.GetComponent<SpriteRenderer>().color = civProperties.civPrimaryColor;

        Transform child2 = newBorder.transform.GetChild(1); // Gets the second child
        GameObject borderColor2 = child2.gameObject;
        borderColor2.GetComponent<SpriteRenderer>().color = civProperties.civSecondaryColor;

        CellProperties.borders[civProperties.civName].Add(key, newBorder);
    }
}
