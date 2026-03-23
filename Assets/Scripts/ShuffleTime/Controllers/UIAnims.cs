using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIAnims : MonoBehaviour
{
    public Animator anim;
    bool isUp;
    public void goUp()
    {
        if(isUp)
        {
            isUp = false;
            anim.SetBool("Up", false);
        }
        else
        {
            isUp = true;
            anim.SetBool("Up", true);
        }
    }

}
