using UnityEngine;
using UnityEngine.SceneManagement;

public class playerstats : MonoBehaviour
{

    public float playerhealth = 0;
    public float collectablesfound = 0;
    public float maxplayerhealth = 3;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerhealth = maxplayerhealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerhealth == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
