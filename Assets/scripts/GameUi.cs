using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUi : MonoBehaviour
{
   [SerializeField] private GameManager gameManager;
   public void StartGame()
    {
        gameManager.StartGame();
    }
    public void Quitgame()
    {
      Application.Quit();
    } 
    public void MainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
