using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class collectable : MonoBehaviour
{

    
    public int value = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
