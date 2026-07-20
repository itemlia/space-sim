using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class MainMenuUICon : MonoBehaviour
{
    private UIDocument uiDoc;
    private VisualElement rootElement; 
    
    private Button playButton;
    private Button controlsButton;
    private Button quitButton;

    private void Awake()
    {
        uiDoc = GetComponentInChildren<UIDocument>();
        rootElement = uiDoc.rootVisualElement;
        
        playButton = rootElement.Q<Button>("play");
        controlsButton = rootElement.Q<Button>("controls");
        quitButton = rootElement.Q<Button>("quit");
    }

    private void Start()
    {
        playButton.clicked += playOnClicked;
        controlsButton.clicked += controlsOnClicked;
        quitButton.clicked += quitOnClicked;
        
        Cursor.lockState = CursorLockMode.None;
    }

    private void playOnClicked()
    {
        SceneManager.LoadScene("MainLevel");
    }

    private void controlsOnClicked()
    {
        SceneManager.LoadScene("Controls");
    }

    private void quitOnClicked()
    {
        Application.Quit();
    }
}

 
 