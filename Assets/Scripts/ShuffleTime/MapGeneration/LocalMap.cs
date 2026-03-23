using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalMap : MonoBehaviour
{
    [Header("Nodes")]
    [SerializeField] bool isStart;
    public GameObject leftConnect, rightConnect, upConnect, downConnect, wall;
    public bool left, right, up, down;
    public GlobalMap gm;
    public float wait;
    public LayerMask whatIsMap;
    [SerializeField] GameObject thisone;
    
    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.Find("GlobalMap").GetComponent<GlobalMap>();
        
        foreach (Vector3 t in gm.positions)
        {
            if(transform.position == t && !isStart)
            {
                Debug.Log("Destroy Gameobject");
            }
            else
            {
                gm.positions.Add(transform.position);
            }
            
        }
    }
    public void FixedUpdate()
    {

    }
    public void process()
    {
        StartCoroutine(CreateUp());
        StartCoroutine(CreateDown());
        StartCoroutine(CreateLeft());
        StartCoroutine(CreateRight());
    }
    public IEnumerator CreateUp()
    {
        if (gm.currentMaps < gm.MaxMaps)
        {
            //Up
            if (upConnect != null && up)
            {
                int random = Random.Range(0, gm.upLayouts.Length);
                if(upConnect != null)
                {
                    GameObject map = Instantiate(gm.upLayouts[random], upConnect.transform.position, Quaternion.identity);
                    if (map != null)
                    {
                        LocalMap lm = map.GetComponent<LocalMap>();
                        Destroy(lm.downConnect);
                        Destroy(upConnect);
                        yield return new WaitForSeconds(0.1f);
                        lm.process();
                        gm.currentMaps++;
                    }
                    else
                    {
                        Destroy(upConnect);
                    }
                }
            }
        }
    }
    public IEnumerator CreateDown()
    {
        if (gm.currentMaps < gm.MaxMaps)
        {
            //Down
            if (downConnect != null && down)
            {
                int random = Random.Range(0, gm.downLayouts.Length);
                if(downConnect != null)
                {
                    GameObject map = Instantiate(gm.downLayouts[random], downConnect.transform.position, Quaternion.identity);
                    if (map != null)
                    {
                        LocalMap lm = map.GetComponent<LocalMap>();
                        Destroy(lm.upConnect);
                        Destroy(downConnect);
                        yield return new WaitForSeconds(0.2f);
                        lm.process();
                        gm.currentMaps++;
                    }
                    else
                    {
                        Destroy(downConnect);
                    }
                }
            }
        }
    }
    public IEnumerator CreateLeft()
    {
        if (gm.currentMaps < gm.MaxMaps)
        {
            //Left
            if (leftConnect != null && left)
            {
                int random = Random.Range(0, gm.leftLayouts.Length);
                if(leftConnect != null)
                {
                    GameObject map = Instantiate(gm.leftLayouts[random], leftConnect.transform.position, Quaternion.identity);
                    if (map != null)
                    {
                        LocalMap lm = map.GetComponent<LocalMap>();
                        Destroy(leftConnect);
                        Destroy(lm.rightConnect);
                        yield return new WaitForSeconds(0.3f);
                        lm.process();
                        gm.currentMaps++;
                    }
                    else
                    {
                        Destroy(leftConnect);
                    }
                }
            }
        }
    }
    public IEnumerator CreateRight()
    {
        if (gm.currentMaps < gm.MaxMaps)
        {
            //Right
            if (rightConnect != null && right)
            {
                int random = Random.Range(0, gm.rightLayouts.Length);

                if(rightConnect != null)
                {
                    GameObject map = Instantiate(gm.rightLayouts[random], rightConnect.transform.position, Quaternion.identity);
                    if (map != null)
                    {
                        LocalMap lm = map.GetComponent<LocalMap>();
                        Destroy(lm.leftConnect);
                        Destroy(rightConnect);
                        yield return new WaitForSeconds(0.4f);
                        lm.process();
                        gm.currentMaps++;
                    }
                    else
                    {
                        Destroy(rightConnect);
                    }
                }
            }
        }  
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        if(upConnect != null)
        {
            Gizmos.DrawWireSphere(upConnect.transform.position, 0.2f);
        }
        if (downConnect != null)
        {
            Gizmos.DrawWireSphere(downConnect.transform.position, 0.2f);
        }
        if (leftConnect != null)
        {
            Gizmos.DrawWireSphere(leftConnect.transform.position, 0.2f);
        }
        if (rightConnect != null)
        {
            Gizmos.DrawWireSphere(rightConnect.transform.position, 0.2f);
        }
    }


}
