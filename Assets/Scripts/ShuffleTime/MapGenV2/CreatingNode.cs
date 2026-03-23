using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatingNode : MonoBehaviour
{
    [Header("Amount of Nodes")]
    public int maxRangeGridX;
    public int maxRangeGridY;
    public int gridX;
    public int gridY;
    public bool startSpawned, ExitSpawned;
    public float spacing;
    public GameObject node;
    public List<GameObject> nodes;
    // Start is called before the first frame update
    void Start()
    {
        gridX = Random.Range(3, maxRangeGridX);
        gridY = Random.Range(3, maxRangeGridY);
        spawnGrid();
        
    }

    public void spawnGrid()
    {
        for(int x = 0; x < gridX; x++)
        {
            for(int y = 0; y < gridY; y++)
            {
                Vector3 spawnPos = new Vector3(x * spacing, y * spacing, 0);
                spawnNode(spawnPos);
            }
        }
    }

    void spawnNode(Vector3 spawnPos)
    {
        Instantiate(node, spawnPos, Quaternion.identity);
    }
}
