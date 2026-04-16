using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private int currentEnergy;
    [SerializeField] private int energyThreshold = 3;
    [SerializeField] private GameObject boss;
    [SerializeField] private Image energyBar;
    [SerializeField] GameObject gameUi;
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject GameOverMenu;
    [SerializeField] GameObject WinMenu;
    private bool bossCalled = false;
    void Start()
    {
        currentEnergy = 0;
        UpdateEnergyBar();
        boss.SetActive(false);
        MainMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AddEnergy()
    {
        if(bossCalled)
        {
            return;
        }
        currentEnergy += 1;
        UpdateEnergyBar();
        if(currentEnergy == energyThreshold)
        {
            Callboss();
        }
    }
    private void Callboss()
    {
        bossCalled=true;
        boss.SetActive(true);
        gameUi.SetActive(false);
    }
    private void UpdateEnergyBar()
    {
        
        if(energyBar != null)
        {
            float fillAmount=Mathf.Clamp01((float)currentEnergy/(float)energyThreshold);
        energyBar.fillAmount = fillAmount;
        }
    }
    public void MainMenu()
    {
        mainMenu.SetActive(true);
         GameOverMenu.SetActive(false);
         WinMenu.SetActive(false);
         Time.timeScale = 0f;
    }
    public void gameovermenu()
    {
        GameOverMenu.SetActive(true);
        mainMenu.SetActive(false);
          WinMenu.SetActive(false);
         Time.timeScale = 0f;
    }
    public void StartGame()
    {
        mainMenu.SetActive(false);
         GameOverMenu.SetActive(false);
           WinMenu.SetActive(false);
         Time.timeScale = 1f;
    }
    public void wingame()
    {
        WinMenu.SetActive(true);
         mainMenu.SetActive(false);
         GameOverMenu.SetActive(false);
         Time.timeScale = 0f;
    }
}
