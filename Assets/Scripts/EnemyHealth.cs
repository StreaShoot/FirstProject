using UnityEngine;

public class EnemyHealth : HealthClass
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MaxHealth = 1;
        Health = MaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (IsDead())
        {
            Destroy(gameObject);
        }
    }
}
