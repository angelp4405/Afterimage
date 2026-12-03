using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public string firstLevel = "1";
    public string settings;
    
    public GameObject mainMenu;
    public Button playButton;
    public Button settingButton;
    public GameObject SettingsUI;
    public Button exitButton;
    public Button backButton;
    public Button firstButton;
    public Button secondButton;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        SceneManager.LoadScene(firstLevel);
    }

    public void SettingsToggler()
    {
        if(SettingsUI.activeSelf == false)
        {
            SettingsUI.SetActive(true);
            mainMenu.SetActive(false);


        }
        
        else if(SettingsUI.activeSelf == true)
        {
            SettingsUI.SetActive(false);
            mainMenu.SetActive(true);


        }
        
        
        
    }
   
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QUIT!");
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SettingsUI.gameObject.SetActive(!SettingsUI.gameObject.activeSelf);
        }
        
       
    }

}
