using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class UIController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDoc;
    [SerializeField] private AudioSource audioSource;
    private VisualElement root;
    private VisualElement bottom;
    private Label nameText;
    private Label descText;
    private Button continueButton;

    [Header("variables")] 
    [SerializeField] private float typingSpeed;
 
    private void Awake()
    {
        uiDoc = GetComponent<UIDocument>();
        root = uiDoc.rootVisualElement;
        bottom = root.Q<VisualElement>("bottom");
        nameText = root.Q<Label>("name");
        descText = root.Q<Label>("desc");
        continueButton = root.Q<Button>("continue");

        continueButton.clicked += continueOnClicked;
    }

    private void Start()
    {
        setSectionInvisible();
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
        
        continueButton.visible = true;
        continueButton.SetEnabled(true);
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
    private IEnumerator setText(string text, Label label)
    {
        if (audioSource.clip.name == "typing")
        {
            audioSource.Play();
        }
        
        string currentText = "";

        for (int i = 0; i < text.Length + 1; i++)
        {
            currentText = text.Substring(0, i);
            label.text = currentText;
            yield return new WaitForSeconds(typingSpeed);

            if (i == text.Length + 1) 
            {
                audioSource.Stop();
            }
        }
        
    }
    
    public void setTitle(string title)
    {
        setSectionVisible();
        
        StartCoroutine(setText(title, nameText));
    }

    public void setDesc(string desc)
    {
        StartCoroutine(setText(desc, descText));
    }

}
