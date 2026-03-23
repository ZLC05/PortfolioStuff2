using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerColor : MonoBehaviour
{
    public Slider R, G, B;
    SpriteRenderer sprite;
    [SerializeField] bool head, body, legs;
    private void Start()
    {
        if (head)
        {
            R.value = PlayerPrefs.GetFloat("HeadR");
            G.value = PlayerPrefs.GetFloat("HeadG");
            B.value = PlayerPrefs.GetFloat("HeadB");
        }
        else if (body)
        {
            R.value = PlayerPrefs.GetFloat("BodyR");
            G.value = PlayerPrefs.GetFloat("BodyG");
            B.value = PlayerPrefs.GetFloat("BodyB");
        }
        else if (legs)
        {
            R.value = PlayerPrefs.GetFloat("LegsR");
            G.value = PlayerPrefs.GetFloat("LegsG");
            B.value = PlayerPrefs.GetFloat("LegsB");
        }
        sprite = GetComponent<SpriteRenderer>();
        sprite.color = new Color(R.value, G.value, B.value);
    }

    private void Update()
    {
        if (head)
        {
            PlayerPrefs.SetFloat("HeadR", R.value);
            PlayerPrefs.SetFloat("HeadG", G.value);
            PlayerPrefs.SetFloat("HeadB", B.value);
            sprite.color = new Color(R.value, G.value, B.value);
        }
        else if (body)
        {
            PlayerPrefs.SetFloat("BodyR", R.value);
            PlayerPrefs.SetFloat("BodyG", G.value);
            PlayerPrefs.SetFloat("BodyB", B.value);
            sprite.color = new Color(R.value, G.value, B.value);
        }
        else if (legs)
        {
            PlayerPrefs.SetFloat("LegsR", R.value);
            PlayerPrefs.SetFloat("LegsG", G.value);
            PlayerPrefs.SetFloat("LegsB", B.value);
            sprite.color = new Color(R.value, G.value, B.value);
        }
        
    }
}
