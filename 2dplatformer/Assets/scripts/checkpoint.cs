using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class checkpoint : MonoBehaviour
{
    public static Vector2 CurrentCheckpoint = Vector2.zero;

    private void Awake()
    {
        CurrentCheckpoint = Vector2.zero;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("h");
            CurrentCheckpoint = collision.transform.position;
        }
    }
    
}
