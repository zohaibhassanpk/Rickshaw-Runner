using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private bool touched = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && touched == false)
        {
            touched = true;
            GameManager.Instance.ReachFinishLine();
        }
    }
}