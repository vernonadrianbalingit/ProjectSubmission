using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;        // panel with start/tutorial/quit buttons
    public GameObject tutorialPanel;         // panel with instructions
    
    [Header("Main Menu Buttons")]
    public UnityEngine.UI.Button startButton;
    public UnityEngine.UI.Button tutorialButton;
    public UnityEngine.UI.Button quitButton;
    
    [Header("Tutorial Buttons")]
    public UnityEngine.UI.Button backButton;  // button to go back to main menu
    
    [Header("Tutorial Text")]
    public TextMeshProUGUI tutorialText;      // text area for instructions

    void Start()
    {
        // setup button listeners
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartGame);
        }
        
        if (tutorialButton != null)
        {
            tutorialButton.onClick.AddListener(ShowTutorial);
        }
        
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
        
        if (backButton != null)
        {
            backButton.onClick.AddListener(ShowMainMenu);
        }
        
        // make sure main menu shows first
        ShowMainMenu();
    }

    void Update()
    {
        // space/enter to start (only on main menu)
        if (mainMenuPanel != null && mainMenuPanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                StartGame();
            }
        }
        
        // escape to go back or quit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (tutorialPanel != null && tutorialPanel.activeInHierarchy)
            {
                ShowMainMenu();
            }
            else
            {
                QuitGame();
            }
        }
    }

    public void StartGame()
    {
        // ensure time scale is normal before loading scene
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        
        // load the main game scene
        SceneManager.LoadScene("Main");
    }
    
    public void ShowTutorial()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (tutorialPanel != null) tutorialPanel.SetActive(true);
    }
    
    public void ShowMainMenu()
    {
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        
        // in editor, just stop playing
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

