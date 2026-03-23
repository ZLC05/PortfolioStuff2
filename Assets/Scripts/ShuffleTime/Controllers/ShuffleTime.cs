using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShuffleTime : MonoBehaviour
{
    [SerializeField] int[] cardID;
    [SerializeField] string[] cardText;
    [SerializeField] TextMeshProUGUI[] cards;
    [SerializeField] GameObject UI;
    [SerializeField] PlayerController pc;
    // Start is called before the first frame update
    void Start()
    {
        UI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startSuffleTime()
    {
        UI.SetActive(true);
        for (int i = 0; i < cards.Length; i++)
        {
            cardID[i] = Random.Range(0, cardText.Length);
            cards[i].text = cardText[cardID[i]];
            
        }

    }

    public void ChooseCard1(int TheNum)
    {
        UI.SetActive(false);
        TheNum = cardID[0];
        if(TheNum == 0)
        {
            pc.jumpPWR += 0.5f;
            pc.DJumpPWR += 2;
        }
        else if(TheNum == 1)
        {
            pc.dashCooldownReset--;
            pc.dashCooldown = 0;
            pc.allowedDash = true;
        }
        else
        {
            pc.jumpValue++;
        }
    }
    public void ChooseCard2(int TheNum)
    {
        UI.SetActive(false);
        TheNum = cardID[1];
        if (TheNum == 0)
        {
            pc.jumpPWR += 0.5f;
            pc.DJumpPWR += 2;
        }
        else if (TheNum == 1)
        {
            pc.dashCooldownReset--;
            pc.dashCooldown = 0;
            pc.allowedDash = true;
        }
        else
        {
            pc.jumpValue++;
        }
    }
    public void ChooseCard3(int TheNum)
    {
        UI.SetActive(false);
        TheNum = cardID[2];
        if (TheNum == 0)
        {
            pc.BasePWR += 1;
            pc.DJumpPWR += 2;
        }
        else if (TheNum == 1)
        {
            pc.dashCooldownReset--;
            pc.dashCooldown = 0;
            pc.allowedDash = true;
        }
        else
        {
            pc.jumpValue++;
        }
    }
}
