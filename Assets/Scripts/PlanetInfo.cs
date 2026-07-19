using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class PlanetInfo : ScriptableObject
{
    public string planetName;
    public List<Facts> planetFacts;
}

[System.Serializable]

public struct Facts
{
    public int factNumber;
    [TextArea]
    public string factDescription;
}