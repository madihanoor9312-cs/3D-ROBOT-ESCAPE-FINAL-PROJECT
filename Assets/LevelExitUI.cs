using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelExitUI : MonoBehaviour
{
    public GameObject levelCompletePanel;
    public Button nextLevelButton;
    public string nextSceneName = "Level3"; 
    void Start()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(LoadNextLevel);
    }

    public void ShowNextLevelButton()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}