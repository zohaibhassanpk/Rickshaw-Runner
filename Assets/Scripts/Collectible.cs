using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 1;
    public float rotationSpeed = 100f;

    private bool collected = false;

    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && collected == false)
        {
            collected = true;
            GameManager.Instance.AddScore(value);
            Destroy(gameObject);
        }
    }
}