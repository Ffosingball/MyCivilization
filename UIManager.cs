using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject worldGenPanel, groupsPanel, filtersPanel;

    private GameObject currentActivePanel;


    private void Start()
    {
        worldGenPanel.SetActive(false);
        groupsPanel.SetActive(false);
        filtersPanel.SetActive(false);
        currentActivePanel = groupsPanel;
    }


    public void openWorldGenPanel()
    {
        currentActivePanel.SetActive(false);
        worldGenPanel.SetActive(true);
        currentActivePanel = worldGenPanel;
    }


    public void openGroupsPanel()
    {
        currentActivePanel.SetActive(false);
        groupsPanel.SetActive(true);
        currentActivePanel = groupsPanel;
    }


    public void openFiltersPanel()
    {
        currentActivePanel.SetActive(false);
        filtersPanel.SetActive(true);
        currentActivePanel = filtersPanel;
    }
}
