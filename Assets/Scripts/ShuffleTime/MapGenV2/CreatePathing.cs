using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatePathing : MonoBehaviour
{
    [SerializeField] CreatingNode cn;
    [SerializeField] Sprite[] spriteArray;

    public void Activate()
    {
        cn = GetComponent<CreatingNode>();
        foreach(GameObject node in cn.nodes)
        {
            NodeID NID = node.GetComponent<NodeID>();
            if(NID.up && NID.down && NID.left && NID.right)
            {
                node.GetComponent<SpriteRenderer>().sprite = spriteArray[0];
            }
            else if(NID.up && NID.down && NID.left && !NID.right)
            {
                node.GetComponent<SpriteRenderer>().sprite = spriteArray[1];
            }
            else if (NID.up && NID.down && !NID.left && NID.right)
            {
                node.GetComponent<SpriteRenderer>().sprite = spriteArray[2];
            }
            else if (NID.up && !NID.down && NID.left && NID.right)
            {
                node.GetComponent<SpriteRenderer>().sprite = spriteArray[3];
            }
            else if (!NID.up && NID.down && NID.left && NID.right)
            {
                node.GetComponent<SpriteRenderer>().sprite = spriteArray[4];
            }
        }
    }
}
