using UnityEngine;

public class LifeTimer : MonoBehaviour
{
    [SerializeField] private float lifespan = 120f;

    private void Start()
    {
        Destroy(gameObject, lifespan);
    }
}