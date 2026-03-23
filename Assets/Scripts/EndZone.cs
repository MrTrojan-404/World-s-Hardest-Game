using UnityEngine;

public class EndZone : MonoBehaviour
{
   void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Win");
            other.GetComponent<PlayerController>().ResetToStart();
        }
    }
}