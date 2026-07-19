using System;
using UnityEngine;

public class Mercury : MonoBehaviour
{
    [Header("components")] 
    [SerializeField] private PlanetInfo infoSO;
    [SerializeField] private UIController uiController;

    private void Awake()
    {
        uiController = GameObject.Find("UI").GetComponent<UIController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        uiController.setTitle(infoSO.name);
        Debug.Log(infoSO.name);
        uiController.setDesc(infoSO.planetFacts[1].factDescription);
        Debug.Log(infoSO.planetFacts[1].factDescription);
    }
}
