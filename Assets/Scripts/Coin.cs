using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    void Start()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(value);
            Destroy(gameObject);
        }
    }
}
