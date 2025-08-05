using UnityEngine;

public class getCoint : MonoBehaviour
{
    public GameObject coin;

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            Destroy(coin);
        }
    }
}