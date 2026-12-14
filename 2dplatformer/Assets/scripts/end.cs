using UnityEditor;
using UnityEngine;

public class end : MonoBehaviour
{


    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.CompareTag("Player"))
        {
            EditorApplication.ExitPlaymode();

        }
    }
    
}
