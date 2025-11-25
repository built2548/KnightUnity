using UnityEngine;
using UnityEngine.InputSystem;

public class CoinScript : MonoBehaviour
{
    [SerializeField] int pointForCoinPickup = 100;

    bool wasCollected = false;
 
     void OnTriggerEnter2D(Collider2D other)
     {
        if (other.tag == "Player")
        {
            wasCollected = true;
            FindObjectOfType<GameSession>().AddToScore(pointForCoinPickup);
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
     }

}
