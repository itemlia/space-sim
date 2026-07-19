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
        uiController.setText(infoSO.planetFacts[1].factDescription);
    }
}
