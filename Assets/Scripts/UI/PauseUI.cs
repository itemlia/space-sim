using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class PauseUI : MonoBehaviour
{
    private UIDocument uiDoc;
    private VisualElement rootElement;
    
    private Button playButton;
    private Button quitButton;

    private void Awake()
    {
        uiDoc = GetComponentInChildren<UIDocument>();
        rootElement = uiDoc.rootVisualElement;
        
        playButton = rootElement.Q<Button>("play");
        quitButton = rootElement.Q<Button>("quit");
        
        playButton.clicked += playOnClicked;
        quitButton.clicked += quitOnClicked;
    }

    private void Start()
    {
        rootElement.visible = false;
    }

    public void setPaused()
    {
        rootElement.visible = true;
        Time.timeScale = 0;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
    private void playOnClicked()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        rootElement.visible = false;
    }

    private void quitOnClicked()
    {
        Application.Quit();
    }
}

 
 