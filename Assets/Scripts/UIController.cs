using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class UIController : MonoBehaviour
{
    private UIDocument uiDoc;
    private VisualElement root;
    private VisualElement bottom;
    private Label labelText;
    private Button continueButton;

    [Header("variables")] 
    [SerializeField] private float typingSpeed;
    private void Awake()
    {
        uiDoc = GetComponent<UIDocument>();
        root = uiDoc.rootVisualElement;
        bottom = root.Q<VisualElement>("bottom");
        labelText = root.Q<Label>("desc");
        continueButton = root.Q<Button>("continueButton");

        continueButton.clicked += continueOnClicked;
    }

    private void continueOnClicked()
    {
        continueButton.visible = false;
        continueButton.SetEnabled(false);
        
        setSectionInvisible();
    }

    private void setSectionVisible()
    {
        bottom.visible = true;
        bottom.SetEnabled(true);
    }
    
    private void setSectionInvisible()
    {
        bottom.visible = false;
        bottom.SetEnabled(false);
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        Time.timeScale = 1;
    }
    
    //typewriter effect
    public IEnumerator setText(string text)
    {
        string currentText = "";

        for (int i = 0; i < text.Length + 1; i++)
        {
            currentText = text.Substring(0, i);
            labelText.text = currentText;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
