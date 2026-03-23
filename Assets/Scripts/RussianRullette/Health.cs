using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [Header("Life")]
    public int EnemyHP, PlayerHP;
    public int numOfHearts;
    [SerializeField] Image[] Enemyhearts, Playerhearts;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HealthSystem();
        if(EnemyHP <= 0)
        {
            SceneManager.LoadScene(2);
        }
        if(PlayerHP <= 0)
        {
            SceneManager.LoadScene(3);
        }
    }
    void HealthSystem()
    {
        if (PlayerHP > numOfHearts)
        {
            PlayerHP = numOfHearts;
        }
        for (int i = 0; i < Playerhearts.Length; i++)
        {
            if (i < PlayerHP)
            {
                Playerhearts[i].sprite = fullHeart;
            }
            else
            {
                Playerhearts[i].sprite = emptyHeart;
            }
            if (i < numOfHearts)
            {
                Playerhearts[i].enabled = true;
            }
            else
            {
                Playerhearts[i].enabled = false;
            }
        }
        if (EnemyHP > numOfHearts)
        {
            EnemyHP = numOfHearts;
        }
        for (int i = 0; i < Enemyhearts.Length; i++)
        {
            if (i < EnemyHP)
            {
                Enemyhearts[i].sprite = fullHeart;
            }
            else
            {
                Enemyhearts[i].sprite = emptyHeart;
            }
            if (i < numOfHearts)
            {
                Enemyhearts[i].enabled = true;
            }
            else
            {
                Enemyhearts[i].enabled = false;
            }
        }
    }
}
