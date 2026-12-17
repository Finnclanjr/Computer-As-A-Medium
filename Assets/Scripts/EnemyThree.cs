using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyThree : MonoBehaviour
{

    public float Elives; 
    public GameObject explosionPrefab;
    private GameManager gameManager;
    public int lives = 3;

    // Start is called before the first frame update
    void Start()
    {
        {
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            Elives = 3; 
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LoseALife()
    {

       
        Elives--;
        if (Elives == 0)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
            gameManager.AddScore(20);
        }
    }
    

    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Player")
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
        else if (whatDidIHit.tag == "Weapons")
        {
            Destroy(whatDidIHit.gameObject);
            LoseALife();

        }
    }
  }
