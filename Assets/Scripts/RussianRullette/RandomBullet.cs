using UnityEngine;
using TMPro;
using System.Collections;
using Unity.VisualScripting;

public class RandomBullet : MonoBehaviour
{
    
    public int enemyReveals, enemyHeals, enemyDDs, enemySkips;
    public bool ddActivated, enemyKnowsBulletIsBad, enemyKnowsBulletIsGood;
    public SpriteRenderer showTheBullets;
    public bool[] loaded;
    Animator anim;
    [SerializeField] bool facingEnemy, playerTurn, gunFlipping;
    int bulletLeft;
    [SerializeField] GameObject realBullet, fakeBullet, ShootPos;
    [SerializeField] int playerCoins, enemyCoins;
    [SerializeField] TextMeshProUGUI enemyTextCoins, playerTextCoins, enemyText;
    [SerializeField] GameObject playerUI, enemyUI;
    // Start is called before the first frame update
    void Start()
    {
        
        anim = GetComponent<Animator>();
        playerTurn = true;
        playerTextCoins.text = playerCoins.ToString();
        enemyTextCoins.text = enemyCoins.ToString();
        FlipGun();
        loadGun();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTurn == false)
        {
            playerUI.SetActive(false);
        }
        else
        {
            playerUI.SetActive(true);
        }
        if(gunFlipping == true)
        {

            GameObject gun = GameObject.Find("Gun");

            while (gun.transform.rotation.z != 180 || gun.transform.rotation.z != 180) 
            {
                gun.transform.Rotate(new Vector3(0f, 0f, 180) * Time.deltaTime);
            }
        }
    }
    void PlayerTurn()
    {
        UIControl ui = GameObject.Find("Items").GetComponent<UIControl>();
        ui.openedMenu = false;
        ui.ItemsMenu();
        if(facingEnemy == true)
        {

            if (facingEnemy)
            {
                facingEnemy = false;
                anim.SetBool("FacingEnemy", false);
            }
            else
            {
                facingEnemy = true;
                anim.SetBool("FacingEnemy", true);
            }
        }
    }
    IEnumerator EnemyTurn()
    {
        int itemsOwned = enemyDDs + enemyHeals + enemyReveals + enemySkips;
        if(itemsOwned > 0)
        {
            enemyText.text = "The enemy is using an Item...";
            StartCoroutine(EnemyItemUse());
        }
        if(facingEnemy == false)
        {
            
            FlipGun();
        }
        yield return new WaitForSeconds(2f);
        if (enemyCoins != 0)
        {
            if (enemyKnowsBulletIsBad == true && enemyCoins > 0)
            {
                FlipGun();
                enemyText.text = "The Enemy Flipped the gun towards you...";
                yield return new WaitForSeconds(2f);
                enemyText.text = "";
                Shoot();
            }
            else if(enemyKnowsBulletIsGood)
            {
                Shoot();
            }
            else
            {

                int action = Random.Range(0, 2);
                if (action == 0)
                {
                    enemyText.text = "";
                    Shoot();
                }
                else
                {


                    FlipGun();
                    enemyText.text = "The Enemy Flipped the gun towards you...";
                    yield return new WaitForSeconds(2f);
                    enemyText.text = "";
                    Shoot();
                }
            }

        }
        
        else
        {
            enemyText.text = "";
            Debug.Log("Doesnt have enough coins");
            Shoot();
        }
    }

    public void loadGun()
    {
        for(int l = 0; l < 3; l++)
        {
            UIControl items = GameObject.Find("Items").GetComponent<UIControl>();
            int obtain = Random.Range(0, 4);
            if(obtain == 0)
            {
                items.skipsOwned++;
            }
            else if(obtain == 1)
            {
                items.revealsOwned++;
            }
            else if(obtain == 2)
            {
                items.healsOwned++;
            }
            else if(obtain == 3)
            {
                items.DDOwned++;
            }
            
            int EnemyObtain = Random.Range(0, 4);
            if (EnemyObtain == 0)
            {
                enemySkips++;
            }
            else if (EnemyObtain == 1)
            {
                enemyReveals++;
            }
            else if (EnemyObtain == 2)
            {
                enemyHeals++;
            }
            else if (EnemyObtain == 3)
            {
                enemyDDs++;
            }
            items.UpdateUI();
        }
        bulletLeft = 6;
        for (int i = 0; i < loaded.Length; i++)
        {
            int isLoaded = Random.Range(0, 3);
            Debug.Log(isLoaded);
            if(isLoaded == 1)
            {
                loaded[i] = true;
            }
            else
            {
                loaded[i] = false;
            }
            
        }
        int guarenteedLoad = Random.Range(0, loaded.Length);
        Debug.Log("the loaded bullet is " + guarenteedLoad);
        loaded[guarenteedLoad] = true;

    }
    public void Shoot()
    {
        enemyText.text = "";
        int isLoaded = bulletLeft;
        bulletLeft--;
        isLoaded--;
        Debug.Log(isLoaded);
        if (loaded[isLoaded] == false)
        {
            Debug.Log("safe");
            if(playerTurn == true && !facingEnemy)
            {
                playerCoins++;
                playerTextCoins.text = playerCoins.ToString();
            }
            else if(playerTurn == false && facingEnemy)
            {
                enemyCoins++;
                enemyTextCoins.text = enemyCoins.ToString();
            }
            else if(playerTurn == true && facingEnemy)
            {
                playerCoins--;
                playerTextCoins.text = playerCoins.ToString();
            }
            else if(playerTurn == false && !facingEnemy)
            {
                enemyCoins--;
                enemyTextCoins.text = enemyCoins.ToString();
            }
            Instantiate(fakeBullet, ShootPos.transform.position, Quaternion.identity);
            if (ddActivated)
            {
                ddActivated = false;
            }
        }
        else
        {
            Health hp = GameObject.Find("Health").GetComponent<Health>();
            if (facingEnemy)
            {
                if(playerTurn == true)
                {
                    playerCoins--;
                    playerTextCoins.text = playerCoins.ToString();
                }
                hp.EnemyHP--;
                if (ddActivated)
                {
                    hp.EnemyHP--;
                    ddActivated = false;
                }
            }
            else
            {
                if (playerTurn == false)
                {
                    enemyCoins--;
                    enemyTextCoins.text = enemyCoins.ToString();
                }
                hp.PlayerHP--;
                if (ddActivated)
                {
                    hp.PlayerHP--;
                    ddActivated = false;
                }
            }
            Instantiate(realBullet, ShootPos.transform.position, Quaternion.identity);
        }
            
        if(bulletLeft == 0)
        {
            loadGun();
        }
        if(playerTurn == false)
        {
            playerTurn = true;
            PlayerTurn();
        }
        else
        {
            
            playerTurn = false;
            StartCoroutine(EnemyTurn());
            
        }
        showTheBullets.color = Color.white;
        enemyKnowsBulletIsGood = false;
        enemyKnowsBulletIsBad = false;

    }
    public void ShowBullet()
    {
        int isLoaded = bulletLeft;
        isLoaded--;
        if (loaded[isLoaded] == true)
        {
            showTheBullets.color = Color.red;
        }
        else
        {
            showTheBullets.color = Color.green;
        }
    }
    public void Skip()
    {
        bulletLeft--;
        if(bulletLeft == 0)
        {
            loadGun();

        }
        showTheBullets.color = Color.white;
        enemyKnowsBulletIsGood = false;
        enemyKnowsBulletIsBad = false;
    }
    public void FlipGun()
    {
        if(playerTurn == true && playerCoins > 0)
        {
            if (facingEnemy)
            {
                facingEnemy = false;
                anim.SetBool("FacingEnemy", false);
            }
            else
            {
                facingEnemy = true;
                anim.SetBool("FacingEnemy", true);
            }
        }
        else if(playerTurn == false)
        {
            if (facingEnemy)
            {
                facingEnemy = false;
                anim.SetBool("FacingEnemy", false);
            }
            else
            {
                facingEnemy = true;
                anim.SetBool("FacingEnemy", true);
            }
        }

    }

    IEnumerator EnemyItemUse()
    {
        Health hp = GameObject.Find("Health").GetComponent<Health>();

        if(hp.EnemyHP < 5 && enemyHeals > 0)
        {
            enemyText.text = "The Enemy has used a bandage";
            enemyHeals--;
            hp.EnemyHP++;
            yield return new WaitForSeconds(1);
        }
        if(enemyReveals > 0 && enemySkips > 0 || enemyReveals > 0 && enemyCoins > 0)
        {
            enemyText.text = "The Enemy knows what bullet it is";
            int isLoaded = bulletLeft;
            isLoaded--;
            enemyReveals--;
            if (loaded[isLoaded] == true)
            {
                enemyKnowsBulletIsGood = false;
                enemyKnowsBulletIsBad = true;
            }
            else
            {
                enemyKnowsBulletIsGood = true;
                enemyKnowsBulletIsBad = false;
            }
            yield return new WaitForSeconds(1);
        }
        if(enemyKnowsBulletIsBad && enemyCoins == 0 && enemySkips > 0)
        {
            enemyText.text = "The enemy skipped its turn";
            enemySkips--;
            Skip();
            yield return new WaitForSeconds(1);
        }
        else if(enemyKnowsBulletIsBad && enemyCoins > 0 && enemyDDs > 0)
        {
            enemyText.text = "The Enemy activated its Double Damage";
            enemyDDs--;
            ddActivated = true;
            Debug.Log("shoot the player");

            yield return new WaitForSeconds(1);
        }
        else if(enemyKnowsBulletIsBad && enemyCoins > 0)
        {
            enemyText.text = "";
            Debug.Log("shoot the player");
            yield return new WaitForSeconds(1);
        }
        if(hp.EnemyHP < 3)
        {
            int isLoaded = bulletLeft;
            int itemUse = Random.Range(0, 2);
            isLoaded--;
            if (loaded[isLoaded] == true && itemUse == 1)
            {
                enemyText.text = "The enemy skipped its turn";
                enemySkips--;
                Skip();
                yield return new WaitForSeconds(1);
            }
        }
        
    }
}
