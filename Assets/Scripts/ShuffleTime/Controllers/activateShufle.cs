using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activateShufle : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ShuffleTime st = GameObject.Find("CardSelect").GetComponent<ShuffleTime>();
            st.startSuffleTime();
            Destroy(this.gameObject);
        }
    }

    // Start is called before the first frame update
}
