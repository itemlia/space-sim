using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlanetScript : MonoBehaviour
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
        uiController.setDesc(infoSO.planetFacts[Random.Range(0, infoSO.planetFacts.Count)].factDescription);
    }
}
