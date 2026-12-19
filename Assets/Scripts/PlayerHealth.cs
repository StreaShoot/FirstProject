using UnityEngine;

public class PlayerHealth : HealthClass
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        MaxHealth = 10;
        Health = MaxHealth;
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
}
