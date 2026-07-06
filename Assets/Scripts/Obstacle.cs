using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private bool hasHitPlayer = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && hasHitPlayer == false)
        {
            hasHitPlayer = true;
            GameManager.Instance.TakeDamage(1);
        }
    }
}