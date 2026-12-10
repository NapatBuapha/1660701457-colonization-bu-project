using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;
    [SerializeField]
    private List<GameObject> NationInformationPanels;

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectEuropeNation(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectEuropeNation(int i)
    {
        DisableAllNationMenu();

        index = i;
        Settings.playerNationId = index;

        if (leaderSprites[index] != null)
            leaderImage.sprite = leaderSprites[index];
        if (NationInformationPanels[index] != null)
            NationInformationPanels[index].SetActive(true);

    }

    private void DisableAllNationMenu()
    {
        foreach (var panels in NationInformationPanels)
        {
            panels.SetActive(false);
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
