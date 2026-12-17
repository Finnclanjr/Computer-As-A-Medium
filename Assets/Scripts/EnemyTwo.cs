using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTwo : MonoBehaviour

{
    public GameObject explosionPrefab;
    private GameManager gameManager;
    private int spawnMove;


    // Start is called before the first frame update
    void Start()
    {

        {
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            spawnMove = Random.Range(0, 2);

        }
    }

    // Update is called once per frame
    void Update()
    {
       
        if (transform.position.y < -6.5f)
        {
            Destroy(this.gameObject);
        }
        switch (spawnMove)

        {
            case 0:
                transform.Translate(new Vector3(-1, 1, 0) * Time.deltaTime * 2.5f);
                break;

            case 1:
                transform.Translate(new Vector3(1, 1, 0) * Time.deltaTime * 2.5f);
                break;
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
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.AddScore(5);
            Destroy(this.gameObject);
        }
    }
        


}
