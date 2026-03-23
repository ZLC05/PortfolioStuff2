using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    public bool openedMenu;
    [SerializeField] Animator anim;
    [SerializeField] GameObject arrow;
    public int skipsOwned, healsOwned, DDOwned, revealsOwned;
    [SerializeField] TextMeshProUGUI skips, heals, reveals, dd;
    private void Start()
    {
        ItemsMenu();
    }
    public void UpdateUI()
    {
        skips.text = skipsOwned.ToString();
        heals.text = healsOwned.ToString();
        reveals.text = revealsOwned.ToString();
        dd.text = DDOwned.ToString();
    }
    public void ItemsMenu()
    {
        if (openedMenu)
        {
            openedMenu = false;
            anim.SetBool("Open", true);
            arrow.transform.Rotate(0, 0, 180);
        }
        else
        {
            openedMenu = true;
            anim.SetBool("Open", false);
            arrow.transform.Rotate(0, 0, 180);
        }
    }
    public void Heal()
    {
        if(healsOwned > 0)
        {
            healsOwned--;
            Health hp = GameObject.Find("Health").GetComponent<Health>();
            hp.PlayerHP++;
            UpdateUI();
        }
    }
    public void SkipTurn()
    {
        if(skipsOwned > 0) 
        {
            RandomBullet gun = GameObject.Find("Gun").GetComponent<RandomBullet>();
            gun.Skip();
            skipsOwned--;
            UpdateUI();
        }

    }

    public void DoubleDamage()
    {
        if(DDOwned > 0)
        {
            RandomBullet gun = GameObject.Find("Gun").GetComponent<RandomBullet>();
            gun.ddActivated = true;
            DDOwned--;
            UpdateUI();
        }
    }

    public void Show()
    {
        if(revealsOwned > 0)
        {
            revealsOwned--;
            RandomBullet gun = GameObject.Find("Gun").GetComponent<RandomBullet>();
            gun.ShowBullet();
            UpdateUI();
        }
    }
}
