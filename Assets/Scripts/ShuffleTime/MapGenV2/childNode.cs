using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class childNode : MonoBehaviour
{
    [SerializeField] bool up, down, left, right;
    bool detected;
    float destroyTimer = 3;
    void Start()
    {
        destroyTimer = destroyTimer -1f * Time.deltaTime;
        if(destroyTimer < 0 && !detected)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Node")
        {
            detected = true;
            if (up)
            {
                int random = Random.Range(0, 4);
                if(random == 0)
                {
                    GetComponentInParent<NodeID>().up = true;
                }
            }
            if (down)
            {
                int random = Random.Range(0, 4);
                if (random == 0)
                {
                    GetComponentInParent<NodeID>().down = true;
                }
            }
            if (left)
            {
                int random = Random.Range(0, 4);
                if (random == 0)
                {
                    GetComponentInParent<NodeID>().left = true;
                }
            }
            if (right)
            {
                int random = Random.Range(0, 4);
                if (random == 0)
                {
                    GetComponentInParent<NodeID>().right = true;
                }
            }
            
        }
    }
}
