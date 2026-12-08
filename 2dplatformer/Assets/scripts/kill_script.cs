using UnityEngine;
using UnityEngine.SceneManagement;

public class kill_script : MonoBehaviour
{
    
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

            playerstats playerhealth = collision.gameObject.GetComponent<playerstats>();
            playerhealth.playerhealth -= 3;
        }
    }
}
