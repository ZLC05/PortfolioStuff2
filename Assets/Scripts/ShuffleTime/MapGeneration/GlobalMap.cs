using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalMap : MonoBehaviour
{
    [Header("Max amount of Map")]
    public int MaxMaps;
    public int currentMaps;

    [Header("The Map Layouts")]
    public GameObject[] upLayouts;
    public GameObject[] downLayouts;
    public GameObject[] leftLayouts;
    public GameObject[] rightLayouts;

    [Header("Map Array")]
    public List<Vector3> positions;
    
    public void startCreating()
    {
        LocalMap lm = GameObject.Find("Start").GetComponent<LocalMap>();
        lm.process();
    }
}
