using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeID : MonoBehaviour
{
    CreatingNode cn;
    [SerializeField] bool exit, start;
    public bool created;


    [Header("Open Nodes")]
    public GameObject upPoint, downPoint, leftPoint, rightPoint;
    public bool up, down, left, right;
    SpriteRenderer sr;
    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cn = GameObject.Find("NodeCreation").GetComponent<CreatingNode>();
        cn.nodes.Add(gameObject);
        if(cn.nodes.Count == (cn.gridX * cn.gridY))
        {
            float gridNum = (cn.gridY * cn.gridX) / 2;
            int random = Random.Range((cn.gridX * cn.gridY) / 2, cn.nodes.Count);
            Debug.Log(random + " Is The Number and " + gridNum + " Is the average of X and Y");
            cn.nodes[random].GetComponent<NodeID>().exit = true;
            cn.nodes[random].GetComponent<SpriteRenderer>().color = Color.red;
            CreatePathing CP = GameObject.Find("NodeCreation").GetComponent<CreatePathing>();
            CP.Activate();
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
