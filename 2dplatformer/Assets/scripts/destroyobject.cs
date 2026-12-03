using UnityEngine;

public class destroyobject : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerstats playercoins = collision.gameObject.GetComponent<playerstats>();
            playercoins.collectablesfound += 1;
            Destroy(transform.parent.gameObject);
        }
    }
}
