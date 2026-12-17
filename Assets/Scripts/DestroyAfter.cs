using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    public float lifetime = 0.6f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}