using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject MainCam;
    public GameObject DrivingCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        MainMenu.SetActive(false);
        MainCam.SetActive(false);
        DrivingCam.SetActive(true);
    }

    public void QuitGame()
{
    #if UNITY_EDITOR
        // If running inside the editor, stop play mode
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        // If running as a built game, quit the application
        Application.Quit();
    #endif
}

}
