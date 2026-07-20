using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class ControlsUI : MonoBehaviour
{
    private UIDocument uiDoc;
    private VisualElement rootElement; 
    
    private Button startButton;
   

    private void Awake()
    {
        uiDoc = GetComponentInChildren<UIDocument>();
        rootElement = uiDoc.rootVisualElement;
        
        startButton = rootElement.Q<Button>("start");
    }

    private void Start()
    {
        startButton.clicked += startOnClicked;
        
        Cursor.lockState = CursorLockMode.None;
    }

    private void startOnClicked()
    {
        SceneManager.LoadScene("MainLevel");
    }

}

 
 