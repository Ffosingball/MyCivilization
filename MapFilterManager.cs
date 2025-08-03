using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class MapFilterManager : MonoBehaviour
{
    [SerializeField]
    private GameObject filterUp, filterDown;
    [SerializeField]
    private MapManager mapManager;

    private GameObject selectedCellFilter = null;
    private List<GameObject> filtersList;
    private bool riverStartFilterOn = false, drinkingWaterFilterOn = false, movingFilterOn = false, shoreFilterOn = false;
    private Coroutine activeCoroutine = null;


    private void Start()
    {
        filtersList = new List<GameObject>();
    }


    public void showSelectedCell(GameObject cell)
    {
        if (selectedCellFilter != null)
            Destroy(selectedCellFilter);

        UniqueCellProperties cellProperties = cell.GetComponent<UniqueCellProperties>();

        selectedCellFilter = mapManager.createCell(filterUp, filterDown, cellProperties.xCoord, cellProperties.yCoord, -21f, cellProperties.cellUp);
    }


    private IEnumerator showStartRiverFilter()
    {
        int counter = 0;
        foreach (KeyValuePair<string, GameObject> cellInfo in CellProperties.allCells)
        {
            UniqueCellProperties cellProperties = cellInfo.Value.GetComponent<UniqueCellProperties>();
            GameObject newFilter = mapManager.createCell(filterUp, filterDown, cellProperties.xCoord, cellProperties.yCoord, -20f, cellProperties.cellUp);

            if (CellProperties.riversStart.Contains(cellInfo.Value))
                newFilter.GetComponent<SpriteRenderer>().color = new Color(0.2f, 0.1f, 0.9f, 0.8f);
            else
                newFilter.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);

            filtersList.Add(newFilter);
            counter++;

            if (counter % 100 == 0)
                yield return null;
        }

        activeCoroutine = null;
    }


    private IEnumerator removeFilter()
    {
        int counter = 0;
        foreach (GameObject filter in filtersList)
        {
            Destroy(filter);
            counter++;

            if (counter % 300 == 0)
                yield return null;
        }

        filtersList = new List<GameObject>();
        activeCoroutine = null;
    }


    public void switchRiverStartFilter()
    {
        if (riverStartFilterOn)
        {
            if (activeCoroutine != null)
                StopCoroutine(activeCoroutine);

            activeCoroutine = StartCoroutine(removeFilter());
            riverStartFilterOn = false;
        }
        else
        {
            if (activeCoroutine != null)
                StartCoroutine(waitUntilEnds(0));
            else
            {
                activeCoroutine = StartCoroutine(showStartRiverFilter());
                riverStartFilterOn = true;
            }
        }
    }


    public void switchShoretFilter()
    {
        if (shoreFilterOn)
        {
            if (activeCoroutine != null)
                StopCoroutine(activeCoroutine);

            activeCoroutine = StartCoroutine(removeFilter());
            shoreFilterOn = false;
        }
        else
        {
            if (activeCoroutine != null)
                StartCoroutine(waitUntilEnds(3));
            else
            {
                activeCoroutine = StartCoroutine(showShoreFilter());
                shoreFilterOn = true;
            }
        }
    }


    public void switchDrinkingWaterFilter()
    {
        if (drinkingWaterFilterOn)
        {
            if (activeCoroutine != null)
                StopCoroutine(activeCoroutine);

            activeCoroutine = StartCoroutine(removeFilter());
            drinkingWaterFilterOn = false;
        }
        else
        {
            if (activeCoroutine != null)
                StartCoroutine(waitUntilEnds(1));
            else
            {
                activeCoroutine = StartCoroutine(showDrinkingWaterFilter());
                drinkingWaterFilterOn = true;
            }
        }
    }


    public void switchMovingFilter()
    {
        if (movingFilterOn)
        {
            if (activeCoroutine != null)
                StopCoroutine(activeCoroutine);

            activeCoroutine = StartCoroutine(removeFilter());
            movingFilterOn = false;
        }
        else
        {
            if (activeCoroutine != null)
                StartCoroutine(waitUntilEnds(2));
            else
            {
                activeCoroutine = StartCoroutine(showMovingFilter());
                movingFilterOn = true;
            }
        }
    }


    private IEnumerator waitUntilEnds(int filterType)
    {
        while (activeCoroutine != null)
            yield return null;

        switch (filterType)
        {
            case 0:
                activeCoroutine = StartCoroutine(showStartRiverFilter());
                riverStartFilterOn = true;
                break;
            case 1:
                activeCoroutine = StartCoroutine(showDrinkingWaterFilter());
                drinkingWaterFilterOn = true;
                break;
            case 2:
                activeCoroutine = StartCoroutine(showMovingFilter());
                movingFilterOn = true;
                break;
            case 3:
                activeCoroutine = StartCoroutine(showShoreFilter());
                shoreFilterOn = true;
                break;
        }
    }


    private IEnumerator showDrinkingWaterFilter()
    {
        int counter = 0;
        foreach (KeyValuePair<string, GameObject> cellInfo in CellProperties.allCells)
        {
            UniqueCellProperties cellProperties = cellInfo.Value.GetComponent<UniqueCellProperties>();
            GameObject newFilter = mapManager.createCell(filterUp, filterDown, cellProperties.xCoord, cellProperties.yCoord, -20f, cellProperties.cellUp);

            if (CellProperties.drinkingWater.Contains(cellInfo.Value))
                newFilter.GetComponent<SpriteRenderer>().color = new Color(0.2f, 0.9f, 0.1f, 0.8f);
            else
                newFilter.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);

            filtersList.Add(newFilter);
            counter++;

            if (counter % 100 == 0)
                yield return null;
        }

        activeCoroutine = null;
    }
    

    private IEnumerator showShoreFilter()
    {
        int counter = 0;
        foreach (KeyValuePair<string, GameObject> cellInfo in CellProperties.allCells)
        {
            UniqueCellProperties cellProperties = cellInfo.Value.GetComponent<UniqueCellProperties>();
            GameObject newFilter = mapManager.createCell(filterUp, filterDown, cellProperties.xCoord, cellProperties.yCoord, -20f, cellProperties.cellUp);

            if (CellProperties.shore.Contains(cellInfo.Value))
                newFilter.GetComponent<SpriteRenderer>().color = new Color(0.9f, 0.9f, 0.1f, 0.8f);
            else
                newFilter.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);

            filtersList.Add(newFilter);
            counter++;

            if (counter % 100 == 0)
                yield return null;
        }

        activeCoroutine = null;
    }


    private IEnumerator showMovingFilter()
    {
        int counter = 0;
        foreach (KeyValuePair<string, GameObject> cellInfo in CellProperties.allCells)
        {
            float r, g, b;
            UniqueCellProperties cellProperties = cellInfo.Value.GetComponent<UniqueCellProperties>();
            GameObject newFilter = mapManager.createCell(filterUp, filterDown, cellProperties.xCoord, cellProperties.yCoord, -20f, cellProperties.cellUp);

            if (CellProperties.passable.Contains(cellInfo.Value))
                g = 0.9f;
            else
                g = 0.1f;

            if (CellProperties.swimable.Contains(cellInfo.Value))
                b = 0.9f;
            else
                b = 0.1f;

            if (CellProperties.impassable.Contains(cellInfo.Value))
                r = 0.9f;
            else
                r = 0.1f;

            newFilter.GetComponent<SpriteRenderer>().color = new Color(r, g, b, 0.8f);

            filtersList.Add(newFilter);
            counter++;

            if (counter % 100 == 0)
                yield return null;
        }

        activeCoroutine = null;
    }
}
