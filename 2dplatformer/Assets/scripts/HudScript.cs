using UnityEngine;
using UnityEngine.UI;
public class display : MonoBehaviour

{

    public Text Healthvalue;
    public Text collectablevalue;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        playerstats playerhealth = player.GetComponent<playerstats>();
        Healthvalue.text = playerhealth.playerhealth.ToString();
        collectablevalue.text = playerhealth.collectablesfound.ToString();
    }
}